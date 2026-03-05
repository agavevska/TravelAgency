using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DomainModels
{
    public class TravelOffer : BaseEntity
    {
        public string? Title { get; set; }
        public int Price { get; set; }
        public int? DurationDays { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public string? TravelOfferImage { get; set; }
        public Guid DestinationId { get; set; }
        public Destination? Destination { get; set; }

        public virtual ICollection<CartItem>? CartItems { get; set; }
        public virtual ICollection<BookingItem>? BookingItems { get; set; }
    }
}
