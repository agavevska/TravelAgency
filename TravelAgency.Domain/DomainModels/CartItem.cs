using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.Identity;

namespace TravelAgency.Domain.DomainModels
{
    public class CartItem : BaseEntity
    {
        public Guid CartId { get; set; }
        public Cart? Cart { get; set; }

        public Guid TravelOfferId { get; set; }
        public TravelOffer? TravelOffer { get; set; }

        public int NumberOfTravelers { get; set; } = 1;

    }
}
