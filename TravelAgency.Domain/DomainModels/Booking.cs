using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TravelAgency.Domain.Identity;

namespace TravelAgency.Domain.DomainModels
{
    public class Booking : BaseEntity
    {
        public string? TravelAgencyApplicationUserId { get; set; }
        public TravelAgencyApplicationUser? User { get; set; } 
        public DateTime BookingDate { get; set; }
        public int TotalPrice { get; set; }
        public string? PaymentIntentId { get; set; }
        public string Status { get; set; } = "Pending";

        public virtual ICollection<BookingItem>? BookingItems { get; set; }

    }
}
