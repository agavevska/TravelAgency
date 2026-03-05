using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DomainModels;

namespace TravelAgency.Service.Interface
{
    public interface IBookingService
    {
        public List<Booking> GetAllBookings();
        public Booking GetBookingDetails(Guid Id);
        List<Booking> GetBookingsByUserId(string userId);
        void UpdateBooking(Booking booking);

    }
}
