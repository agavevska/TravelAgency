using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.Identity;
using TravelAgency.Domain.DomainModels;

namespace TravelAgency.Repository
{
    public class ApplicationDbContext : IdentityDbContext<TravelAgencyApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Booking> Bookings { get; set; }
        public virtual DbSet<BookingItem> BookingItems { get; set; }
        public virtual DbSet<Cart> Carts { get; set; }
        public virtual DbSet<CartItem> CartItems { get; set; }
        public virtual DbSet<Destination> Destinations { get; set; }
        public virtual DbSet<TravelOffer> TravelOffers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Destination>().HasData(
                new Destination
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Paris",
                    Country = "France",
                    Description = "Paris is the capital of France and one of the most visited cities in the world." +
                    "Known for its romantic atmosphere, iconic landmarks such as the Eiffel Tower, " +
                    "the Louvre Museum, and Notre-Dame Cathedral, Paris offers a rich blend of history, " +
                    "art, fashion, and gastronomy. The city is ideal for cultural trips, city breaks," +
                    "romantic getaways, and culinary experiences.",
                },
                new Destination
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Rome",
                    Country = "Italy",
                    Description = "Rome is the capital of Italy and a city where ancient history meets modern life." +
                    "Home to world-famous attractions such as the Colosseum, Roman Forum, and Vatican City," +
                    "Rome offers a unique experience filled with historical monuments, art, architecture," +
                    "and traditional Italian cuisine. Perfect for travelers interested in history, culture," +
                    "and authentic Mediterranean experiences.",
                }
            );
        }

    }
}
