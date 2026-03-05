using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Repository.Interface;
using TravelAgency.Service.Interface;

namespace TravelAgency.Service.Implementation
{
    public class DestinationService : IDestinationService
    {
        private readonly IRepository<Destination> _destinationRepository;

        public DestinationService(IRepository<Destination> destinationRepository)
        {
            _destinationRepository = destinationRepository;
        }

        public List<Destination> GetAllDestinations()
        {
            return _destinationRepository.GetAll(x => x).ToList();
        }

        public Destination? GetById(Guid Id)
        {
            return _destinationRepository.Get(selector: x => x,
                                          predicate: x => x.Id.Equals(Id));
        }

        public Destination? GetByIdWithOffers(Guid Id)
        {
            return _destinationRepository.Get(selector: x => x,
                                          predicate: x => x.Id.Equals(Id),
                                          include: x => x.Include(d => d.TravelOffers));
        }

        public List<Destination> Search(string text)
        {
            return _destinationRepository.GetAll(x => x,
                    d => d.Name.ToLower().Contains(text.ToLower()) ||
                    d.Country.ToLower().Contains(text.ToLower())).ToList();
        }
     
    }
}
