using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Domain.DTO;
using TravelAgency.Repository.Interface;
using TravelAgency.Service.Interface;

namespace TravelAgency.Service.Implementation
{
    public class TravelOfferService : ITravelOfferService
    {
        private readonly IRepository<TravelOffer> _travelOfferRepository;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<CartItem> _cartItemRepository;
        private readonly ICartService _cartService;

        public TravelOfferService(
            IRepository<TravelOffer> travelOfferRepository,
            IRepository<Cart> cartRepository,
            IRepository<CartItem> cartItemRepository,
            ICartService cartService)
        {
            _travelOfferRepository = travelOfferRepository;
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _cartService = cartService;
        }

        public void AddTravelOfferToCart(AddToCartDTO modelDTO, Guid userId)
        {
            var cart = _cartService.GetByUserId(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    Id = Guid.NewGuid(),
                    TravelAgencyApplicationUserId = userId.ToString(),
                    CartItems = new List<CartItem>()
                };

                _cartRepository.Insert(cart);
            }

            var offer = _travelOfferRepository.Get(
                selector: x => x,
                predicate: x => x.Id == modelDTO.SelectedTravelOfferId
            );

            var existing = _cartItemRepository.Get(
                selector: x => x,
                predicate: x =>
                    x.CartId == cart.Id &&
                    x.TravelOfferId == modelDTO.SelectedTravelOfferId
            );

            if (existing == null)
            {
                CartItem newItem = new CartItem
                {
                    Id = Guid.NewGuid(),
                    CartId = cart.Id,
                    TravelOfferId = modelDTO.SelectedTravelOfferId,
                    NumberOfTravelers = modelDTO.NumberOfTravelers
                };

                _cartItemRepository.Insert(newItem);
            }
            else
            {
                existing.NumberOfTravelers += modelDTO.NumberOfTravelers;
                _cartItemRepository.Update(existing);
            }
        }


        public TravelOffer DeleteById(Guid id)
        {
            var offer = GetById(id);
            if (offer == null)
            {
                throw new Exception("Travel Offer not found");
            }
            _travelOfferRepository.Delete(offer);
            return offer;
        }

        public List<TravelOffer> GetAllTravelOffers()
        {
            return _travelOfferRepository.GetAll(selector: x => x,
                include: q => q.Include(t => t.Destination)).ToList();
        }

        public TravelOffer? GetById(Guid id)
        {
            return _travelOfferRepository.Get(selector: x => x,
                                          predicate: x => x.Id.Equals(id),
                                          include: d => d.Include(t => t.Destination));
        }

        public TravelOffer Insert(TravelOffer travelOffer)
        {
            travelOffer.Id = Guid.NewGuid();
            return _travelOfferRepository.Insert(travelOffer);
        }

        public TravelOffer Update(TravelOffer travelOffer)
        {
            return _travelOfferRepository.Update(travelOffer);
        }
    }
}
