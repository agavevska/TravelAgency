using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Service.Interface;

namespace TravelAgency.Web.Controllers
{

    public class CartsController : Controller
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var cart = _cartService.GetByUserIdIncudingTravelOffers(Guid.Parse(userId));
            return View(cart);
        }
        public IActionResult DeleteFromCart(Guid id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _cartService.DeleteFromCart(id);
            return RedirectToAction("Index");
        }
        public IActionResult Order()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _cartService.BookOffer(Guid.Parse(userId));
            return RedirectToAction("Index");
        }

        //public IActionResult PayOrder(string stripeEmail, string stripeToken)
        //{

        //    StripeConfiguration.ApiKey = "<secret_key>";
        //    var customerService = new Stripe.CustomerService();
        //    var chargeService = new ChargeService();

        //    string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    var order = _cartService.GetByUserIdIncudingProducts(Guid.Parse(userId));

        //    var customer = customerService.Create(new CustomerCreateOptions
        //    {
        //        Email = stripeEmail,
        //        Source = stripeToken
        //    });

        //    var charge = chargeService.Create(new ChargeCreateOptions
        //    {
        //        Amount = (Convert.ToInt32(order.TotalPrice) * 100),
        //        Description = "EShop Payment",
        //        Currency = "usd",
        //        Customer = customer.Id
        //    });

        //    if (charge.Status == "succeeded")
        //    {
        //        this.Order();
        //        return RedirectToAction("SuccessPayment");
        //    }
        //    else
        //        return RedirectToAction("NotsuccessPayment");

        //}
        public IActionResult SuccessPayment()
        {
            return View();
        }
    }
}
