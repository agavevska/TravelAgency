using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DTO;
using TravelAgency.Domain.DomainModels;

namespace TravelAgency.Service.Interface
{
    public interface ICartService
    {
        Cart GetByUserId(Guid id);
        CartDTO GetByUserIdIncudingTravelOffers(Guid id);
        AddToCartDTO GetTravelOfferInfo(Guid id);
        void DeleteFromCart(Guid cartItemId);
        bool BookOffer(Guid userId);
    }
}
