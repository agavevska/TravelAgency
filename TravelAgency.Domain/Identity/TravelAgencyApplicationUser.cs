using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TravelAgency.Domain.DomainModels;

namespace TravelAgency.Domain.Identity
{
    public class TravelAgencyApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public Cart? Cart { get; set; }
        public virtual ICollection<Booking>? Bookings { get; set; }
    }
}
