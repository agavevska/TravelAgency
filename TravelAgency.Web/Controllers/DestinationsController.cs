using Microsoft.AspNetCore.Mvc;
using TravelAgency.Service.Interface;

namespace TravelAgency.Web.Controllers
{
    public class DestinationsController : Controller
    {
        private readonly IDestinationService _destinationService;
        private readonly IWeatherService _weatherService;

        public DestinationsController(IDestinationService destinationService,
                                      IWeatherService weatherService)
        {
            _destinationService = destinationService;
            _weatherService = weatherService;
        }

        // GET: Destinations
        public IActionResult Index()
        {
            var destinations = _destinationService.GetAllDestinations();
            return View(destinations);
        }

        // GET: Destinations/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var destination = _destinationService.GetByIdWithOffers(id);

            if (destination == null)
                return NotFound();

            var weather = await _weatherService.GetWeatherForCityAsync(destination.Name);
            ViewBag.Weather = weather;

            return View(destination);
        }

        public IActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction(nameof(Index));

            var results = _destinationService.Search(query);
            return View("Index", results);
        }
    }
}
