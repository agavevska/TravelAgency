using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Domain.DTO;

namespace TravelAgency.Service.Interface
{
    public interface ITravelOfferService
    {
        List<TravelOffer> GetAllTravelOffers();
        TravelOffer? GetById(Guid id);
        TravelOffer Insert(TravelOffer travelOffer);
        TravelOffer Update(TravelOffer travelOffer);
        TravelOffer DeleteById(Guid id);

        void AddTravelOfferToCart(AddToCartDTO modelDTO, Guid userId);
    }
}
