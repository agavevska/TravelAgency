using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Domain.Identity;

namespace TravelAgency.Repository.Data;

public class ApplicationDbContextSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<TravelAgencyApplicationUser> _userManager;
    private readonly IPasswordHasher<TravelAgencyApplicationUser> _passwordHasher;
    private readonly RoleManager<IdentityRole> _roleManager;

    public ApplicationDbContextSeeder(
    ApplicationDbContext context,
    UserManager<TravelAgencyApplicationUser> userManager,
    IPasswordHasher<TravelAgencyApplicationUser> passwordHasher,
    RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _passwordHasher = passwordHasher;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedDestinationsAsync();
        await SeedUsersAsync();
    }

    private async Task SeedRolesAsync()
    {
        if (!await _roleManager.RoleExistsAsync("Admin"))
            await _roleManager.CreateAsync(new IdentityRole("Admin"));

        if (!await _roleManager.RoleExistsAsync("User"))
            await _roleManager.CreateAsync(new IdentityRole("User"));
    }

    private async Task SeedDestinationsAsync()
    {
        var destinations = new List<Destination>
    {
        new Destination
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Paris",
            Country = "France",
            Description = "Paris is the capital of France and one of the most visited cities in the world." +
            "Known for its romantic atmosphere, iconic landmarks such as the Eiffel Tower, " +
            "the Louvre Museum, and Notre-Dame Cathedral, Paris offers a rich blend of history, " +
            "art, fashion, and gastronomy. The city is ideal for cultural trips, city breaks," +
            "romantic getaways, and culinary experiences."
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
            "and authentic Mediterranean experiences."
        },
        new Destination
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Barcelona",
            Country = "Spain",
            Description = "Barcelona is a vibrant coastal city in Spain, known for its unique architecture, " +
            "beautiful beaches, and lively atmosphere. The city is famous for the works of Antoni Gaudí, " +
            "including Sagrada Família and Park Güell. Barcelona combines cultural sightseeing with " +
            "relaxation by the sea, making it an ideal destination for both leisure and active travel."
        }
    };

        foreach (var destination in destinations)
        {
            if (!_context.Destinations.Any(d => d.Id == destination.Id))
            {
                _context.Destinations.Add(destination);
            }
        }

        await _context.SaveChangesAsync();
    }


    private async Task SeedUsersAsync()
    {
        var admin = await _userManager.FindByEmailAsync("admin@travel.com");
        if (admin == null)
        {
            admin = new TravelAgencyApplicationUser
            {
                UserName = "admin@travel.com",
                Email = "admin@travel.com",
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(admin, "Admin123!");
        }

        if (!await _userManager.IsInRoleAsync(admin, "Admin"))
            await _userManager.AddToRoleAsync(admin, "Admin");


        var user = await _userManager.FindByEmailAsync("user@travel.com");
        if (user == null)
        {
            user = new TravelAgencyApplicationUser
            {
                UserName = "user@travel.com",
                Email = "user@travel.com",
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(user, "User123!");
        }

        if (!await _userManager.IsInRoleAsync(user, "User"))
            await _userManager.AddToRoleAsync(user, "User");
    }


}
