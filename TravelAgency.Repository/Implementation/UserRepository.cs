using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.Identity;
using TravelAgency.Repository.Interface;

namespace TravelAgency.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {

        private readonly ApplicationDbContext _context;
        private readonly DbSet<TravelAgencyApplicationUser> entites;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
            this.entites = _context.Set<TravelAgencyApplicationUser>();
        }

        public TravelAgencyApplicationUser GetUserById(string id)
        {
            return entites.First(ent => ent.Id == id);
        }
    }

}
