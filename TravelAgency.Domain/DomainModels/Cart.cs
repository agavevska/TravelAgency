using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.Identity;

namespace TravelAgency.Domain.DomainModels
{
    public class Cart : BaseEntity
    {
        public string? TravelAgencyApplicationUserId { get; set; }
        public TravelAgencyApplicationUser? User { get; set; }

        public virtual ICollection<CartItem>? CartItems { get; set; }
    }
}
