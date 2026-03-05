using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DomainModels
{
    public class BookingItem : BaseEntity
    {
        public Guid BookingId { get; set; }
        public Booking? Booking { get; set; }

        public Guid TravelOfferId { get; set; }
        public TravelOffer? TravelOffer { get; set; }

        public int Price { get; set; }
        public int NumberOfTravelers { get; set; } = 1;
    }
}
