using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using TravelAgency.Service.Interface;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Colors;
using iText.Layout.Properties;
using iText.Kernel.Geom;
using iText.Layout.Borders;


namespace TravelAgency.Web.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IConfiguration _config;

        public BookingsController(IBookingService bookingService, IConfiguration config)
        {
            _bookingService = bookingService;
            _config = config;
        }

        // GET: Bookings
        [Authorize]
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (User.IsInRole("Admin"))
            {
                return View(_bookingService.GetAllBookings());
            }

            return View(_bookingService.GetBookingsByUserId(userId));
        }

        // GET: Bookings/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = _bookingService.GetBookingDetails(id.Value);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        
        private bool BookingExists(Guid id)
        {
            return _bookingService.GetBookingDetails(id) == null ? false : true;
        }

        [Authorize]
        public IActionResult Pay(Guid id)
        {
            var booking = _bookingService.GetBookingDetails(id);

            if (booking == null)
                return NotFound();

            if (booking.Status == "Paid")
                return RedirectToAction("Index");

            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(booking.TotalPrice * 100),
                Currency = "eur",
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true,
                },
            };

            var service = new PaymentIntentService();
            var paymentIntent = service.Create(options);

            booking.PaymentIntentId = paymentIntent.Id;
            _bookingService.UpdateBooking(booking);

            ViewBag.ClientSecret = paymentIntent.ClientSecret;
            ViewBag.BookingId = booking.Id;
            ViewBag.PublishableKey = _config["Stripe:PublishableKey"];

            return View();
        }

        public IActionResult PaymentSuccess(Guid id)
        {
            var booking = _bookingService.GetBookingDetails(id);

            if (booking == null)
                return NotFound();

            booking.Status = "Paid";
            _bookingService.UpdateBooking(booking);

            return View();
        }


        [HttpGet]
        public IActionResult DownloadReceipt(Guid id)
        {
            var booking = _bookingService.GetBookingDetails(id);
            if (booking == null) return NotFound();

            using (var memoryStream = new MemoryStream())
            {
                var writer = new PdfWriter(memoryStream);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf, PageSize.A4);

                document.Add(new Paragraph("TRAVEL AGENCY")
                    .SetFontSize(32)
                    .SimulateBold()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(5));

                document.Add(new Paragraph("Booking Receipt")
                    .SetFontSize(14)
                    .SetTextAlignment(TextAlignment.CENTER)
                    
                    .SetMarginBottom(20));

                var detailsTable = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();
                detailsTable.SetMarginBottom(15);

                detailsTable.AddCell(CreateDetailCell("Booking ID", booking.Id.ToString()));
                detailsTable.AddCell(CreateDetailCell("Date", booking.BookingDate.ToString("dd.MM.yyyy HH:mm")));

                detailsTable.AddCell(CreateDetailCell("Status", booking.Status));
                detailsTable.AddCell(CreateDetailCell("Payment ID", booking.PaymentIntentId ?? "-"));

                document.Add(detailsTable);

                var totalTable = new Table(UnitValue.CreatePercentArray(1)).UseAllAvailableWidth();
                totalTable.SetBackgroundColor(new DeviceGray(0.95f));
                totalTable.SetPadding(15);
                totalTable.SetMarginBottom(20);

                totalTable.AddCell(new Cell()
                    .Add(new Paragraph("TOTAL AMOUNT")
                        .SetFontSize(12)
                        .SimulateBold())
                    .Add(new Paragraph($"{booking.TotalPrice:F2} €")
                        .SetFontSize(24)
                        .SimulateBold()
                        .SetMarginTop(5))
                    .SetBorder(Border.NO_BORDER));

                document.Add(totalTable);

                document.Add(new Paragraph("Travel Offers")
                    .SetFontSize(14)
                    .SimulateBold()
                    .SetMarginBottom(10));

                var offersTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 1, 1.5f, 1.5f }))
                    .UseAllAvailableWidth();
                offersTable.SetMarginBottom(20);

                offersTable.AddHeaderCell(CreateHeaderCell("Offer"));
                offersTable.AddHeaderCell(CreateHeaderCell("Travelers"));
                offersTable.AddHeaderCell(CreateHeaderCell("Unit Price"));
                offersTable.AddHeaderCell(CreateHeaderCell("Total"));

                decimal subtotal = 0;
                foreach (var item in booking.BookingItems)
                {
                    var itemTotal = item.Price * item.NumberOfTravelers;
                    subtotal += itemTotal;

                    offersTable.AddCell(new Cell()
                        .Add(new Paragraph(item.TravelOffer.Title))
                        .SetBorder(new SolidBorder(0.5f)));

                    offersTable.AddCell(new Cell()
                        .Add(new Paragraph(item.NumberOfTravelers.ToString())
                            .SetTextAlignment(TextAlignment.CENTER))
                        .SetBorder(new SolidBorder(0.5f)));

                    offersTable.AddCell(new Cell()
                        .Add(new Paragraph($"{item.Price:F2} €")
                            .SetTextAlignment(TextAlignment.RIGHT))
                        .SetBorder(new SolidBorder(0.5f)));

                    offersTable.AddCell(new Cell()
                        .Add(new Paragraph($"{itemTotal:F2} €")
                            .SetTextAlignment(TextAlignment.RIGHT))
                        .SetBorder(new SolidBorder(0.5f)));
                }

                offersTable.AddCell(new Cell(1, 3)
                    .Add(new Paragraph("Subtotal:")
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SimulateBold())
                    .SetBorder(new SolidBorder(0.5f)));

                offersTable.AddCell(new Cell()
                    .Add(new Paragraph($"{subtotal:F2} €")
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SimulateBold())
                    .SetBorder(new SolidBorder(0.5f)));

                document.Add(offersTable);

                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("Thank you for choosing Travel Agency!")
                    .SimulateItalic()
                    .SetFontSize(11)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontColor(ColorConstants.GRAY));

                document.Close();

                var bytes = memoryStream.ToArray();
                return File(bytes, "application/pdf", $"receipt_{booking.Id:N}.pdf");
            }
        }

        private Cell CreateDetailCell(string label, string value)
        {
            return new Cell()
                .Add(new Paragraph(label)
                    .SetFontSize(10)
                    .SimulateBold()
                    .SetFontColor(ColorConstants.GRAY))
                .Add(new Paragraph(value)
                    .SetFontSize(12)
                    .SetMarginTop(3))
                .SetBorder(Border.NO_BORDER)
                .SetPadding(10);
        }

        private Cell CreateHeaderCell(string text)
        {
            return new Cell()
                .Add(new Paragraph(text)
                    .SimulateBold()
                    .SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(new DeviceGray(0.3f))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetPadding(8);
        }


    }
}
