using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DTO
{
    public class AddToCartDTO
    {
        public Guid SelectedTravelOfferId { get; set; }
        public string? SelectedTravelOfferTitle { get; set; }
        public int SelectedTravelOfferPrice { get; set; }
        public int NumberOfTravelers { get; set; } = 1;
    }
}
