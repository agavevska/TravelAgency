using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Domain.DTO;
using TravelAgency.Service.Interface;

namespace TravelAgency.Web.Controllers
{
    public class TravelOffersController : Controller
    {
        private readonly ITravelOfferService _travelOfferService;
        private readonly ICartService _cartService;
        private readonly IDestinationService _destinationService;

        public TravelOffersController(ITravelOfferService travelOfferService, ICartService cartService, IDestinationService destinationService)
        {
            _travelOfferService = travelOfferService;
            _cartService = cartService;
            _destinationService = destinationService;
        }

        // GET: TravelOffers
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View(_travelOfferService.GetAllTravelOffers());
        }

        // GET: TravelOffers/Details/5
        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            var offer = _travelOfferService.GetById(id);
            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }

        // GET: TravelOffers/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var destinations = _destinationService.GetAllDestinations();
            ViewBag.Destinations = new SelectList(destinations, "Id", "Name");
            return View();
        }

        // POST: TravelOffers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([Bind("Title,Price,DurationDays,AvailableFrom,AvailableTo,DestinationId,TravelOfferImage,Id")] TravelOffer travelOffer)
        {
            if (ModelState.IsValid)
            {
                _travelOfferService.Insert(travelOffer);
                return RedirectToAction(nameof(Index));
            }
            var destinations = _destinationService.GetAllDestinations();
            ViewBag.Destinations = new SelectList(destinations, "Id", "Name");

            return View(travelOffer);
        }

        // GET: TravelOffers/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Guid id)
        {
            var offer = _travelOfferService.GetById(id);
            if (offer == null) return NotFound();

            var destinations = _destinationService.GetAllDestinations();
            ViewBag.Destinations = new SelectList(destinations, "Id", "Name", offer.DestinationId);

            return View(offer);
        }

        // POST: TravelOffers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Guid id, [Bind("Title,Price,DurationDays,AvailableFrom,AvailableTo,DestinationId,TravelOfferImage,Id")] TravelOffer travelOffer)
        {
            if (id != travelOffer.Id)
            {
                return NotFound();
            }

            _travelOfferService.Update(travelOffer);
            return RedirectToAction(nameof(Index));
        }

        // GET: TravelOffers/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(Guid id)
        {
            var offer = _travelOfferService.GetById(id);
            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }

        // POST: TravelOffers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _travelOfferService.DeleteById(id);

            return RedirectToAction(nameof(Index));
        }

        private bool TravelOfferExists(Guid id)
        {
            return _travelOfferService.GetById(id) == null ? false : true;
        }

        [Authorize(Roles = "User")]
        public IActionResult AddToCart(Guid id)
        {
            AddToCartDTO model = _cartService.GetTravelOfferInfo(id);
            return View(model);
        }

        [HttpPost]
        [Authorize]
        public IActionResult AddToCart(AddToCartDTO model)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized();

            _travelOfferService.AddTravelOfferToCart(
                model,
                Guid.Parse(userIdString)
            );

            return RedirectToAction(nameof(Index));
        }
        //public IActionResult AddToCart(AddToCartDTO model)
        //{

        //    if (model == null || model.SelectedTravelOfferId == Guid.Empty)
        //    {
        //        TempData["Error"] = "Неуспешен обид за додавање во кошница.";
        //        return RedirectToAction("Index", "TravelOffers");
        //    }

        //    var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (string.IsNullOrEmpty(userIdString))
        //        return Unauthorized();

        //    _travelOfferService.AddTravelOfferToCart(model, Guid.Parse(userIdString));

        //    TempData["Success"] = $"Додадено во кошница: {model.SelectedTravelOfferTitle}";
        //    return RedirectToAction("Index", "TravelOffers");
        //}
    }
}
