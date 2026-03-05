using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Repository.Interface;
using TravelAgency.Service.Interface;

namespace TravelAgency.Service.Implementation
{
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _bookingRepository;

        public BookingService(IRepository<Booking> bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public List<Booking> GetAllBookings()
        {
            return _bookingRepository.GetAll(selector: x => x,
                include: x => x.Include(y => y.BookingItems).ThenInclude(z => z.TravelOffer)
                .Include(z => z.User)).ToList();
        }

        public Booking GetBookingDetails(Guid Id)
        {
            return _bookingRepository.Get(selector: x => x,
                predicate: x => x.Id == Id,
                include: x => x.Include(y => y.BookingItems)
                .ThenInclude(z => z.TravelOffer).Include(y => y.User));
        }

        public List<Booking> GetBookingsByUserId(string userId)
        {
            return _bookingRepository.GetAll(
                selector: x => x,
                predicate: b => b.TravelAgencyApplicationUserId == userId,
                include: x => x.Include(b => b.User)
            ).ToList();
        }

        public void UpdateBooking(Booking booking)
        {
            _bookingRepository.Update(booking);
        }

    }
}
