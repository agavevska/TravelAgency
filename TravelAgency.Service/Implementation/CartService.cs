using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Domain.DTO;
using TravelAgency.Repository.Interface;
using TravelAgency.Service.Interface;

namespace TravelAgency.Service.Implementation
{
    public class CartService : ICartService
    {
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<CartItem> _cartItemRepository;
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IRepository<BookingItem> _bookingItemRepository;
        private readonly IRepository<TravelOffer> _offerRepository;
        private readonly IUserRepository _userRepository;

        public CartService(
            IRepository<Cart> cartRepository,
            IRepository<CartItem> cartItemRepository,
            IRepository<Booking> bookingRepository,
            IRepository<BookingItem> bookingItemRepository,
            IRepository<TravelOffer> offerRepository,
            IUserRepository userRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _bookingRepository = bookingRepository;
            _bookingItemRepository = bookingItemRepository;
            _userRepository = userRepository;
            _offerRepository = offerRepository;
        }

        public void DeleteFromCart(Guid cartItemId)
        {
            var productInCart = _cartItemRepository.Get(selector: x => x,
                                                                predicate: x => x.Id.Equals(cartItemId));

            if (productInCart == null)
            {
                throw new Exception("Product in cart not found");
            }

            _cartItemRepository.Delete(productInCart);
        }

        public Cart GetByUserId(Guid id)
        {
            return _cartRepository.Get(
                    selector: x => x,
                       predicate: x => x.TravelAgencyApplicationUserId == id.ToString());
        }

        public CartDTO GetByUserIdIncudingTravelOffers(Guid userId)
        {
            var userCart = _cartRepository.Get(
                selector: x => x,
                predicate: x => x.TravelAgencyApplicationUserId == userId.ToString(),
                include: x => x
                    .Include(z => z.CartItems)
                        .ThenInclude(d => d.TravelOffer)
            );

            if (userCart == null)
            {
                return new CartDTO
                {
                    CartItems = new List<CartItem>(),
                    TotalPrice = 0
                };
            }

            var allItems = userCart.CartItems.ToList();

            decimal totalPrice = 0;

            foreach (var item in allItems)
            {
                if (item.TravelOffer != null && item.TravelOffer.Price > 0)
                {
                    totalPrice += (decimal)item.TravelOffer.Price * item.NumberOfTravelers;
                }

            }

            var model = new CartDTO
            {
                CartItems = allItems,
                TotalPrice = totalPrice
            };

            return model;
        }
        public AddToCartDTO GetTravelOfferInfo(Guid id)
        {
            var offer = _offerRepository.Get(selector: x => x,
                predicate: x => x.Id == id);

            if (offer == null)
                throw new Exception("Travel offer not found");

            var dto = new AddToCartDTO
            {
                SelectedTravelOfferId = id,
                SelectedTravelOfferTitle = offer.Title,
                SelectedTravelOfferPrice = offer.Price,
                NumberOfTravelers = 1
            };

            return dto;
        }

        public bool BookOffer(Guid userId)
        {
            var userCart = _cartRepository.Get(
                selector: x => x,
                predicate: x => x.TravelAgencyApplicationUserId == userId.ToString(),
                include: x => x
                    .Include(c => c.CartItems).ThenInclude(d => d.TravelOffer)
                    .Include(c => c.User));

            if (userCart == null || !userCart.CartItems.Any())
                return false;

            var loggedInUser = _userRepository.GetUserById(userId.ToString());

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                TravelAgencyApplicationUserId = loggedInUser.Id,
                User = loggedInUser,
                BookingDate = DateTime.Now,
                TotalPrice = userCart.CartItems.Sum(d => d.TravelOffer.Price * d.NumberOfTravelers),
                PaymentIntentId = null, 
                Status = "Pending"
            };

            _bookingRepository.Insert(booking);

            foreach (var cartItem in userCart.CartItems)
            {
                var bookingItem = new BookingItem
                {
                    Id = Guid.NewGuid(),
                    BookingId = booking.Id,
                    Booking = booking,
                    TravelOfferId = cartItem.TravelOfferId,
                    TravelOffer = cartItem.TravelOffer,
                    NumberOfTravelers = cartItem.NumberOfTravelers,
                    Price = cartItem.TravelOffer.Price
                };

                _bookingItemRepository.Insert(bookingItem);
                booking.BookingItems.Add(bookingItem);
            }

            userCart.CartItems.Clear();
            _cartRepository.Update(userCart);

            return true;
        }
    }
}
