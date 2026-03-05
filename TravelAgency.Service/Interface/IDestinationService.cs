using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DomainModels;

namespace TravelAgency.Service.Interface
{
    public interface IDestinationService
    {
        List<Destination> GetAllDestinations();
        Destination? GetById(Guid Id);
        Destination? GetByIdWithOffers(Guid Id);
        List<Destination> Search(string text);
    }
}
