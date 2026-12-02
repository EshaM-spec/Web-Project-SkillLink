
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SkillLinkApp.Data;
using SkillLinkApp.Hubs;
using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;
using Microsoft.Extensions.Caching.Memory;
namespace SkillLinkApp.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly IHubContext<OfferHub> _hubContext;
        private readonly ICustomerRepoInterface _customerRepo;
        private readonly IServiceRepoInterface _serviceRepo;
        private readonly IRequestRepoInterface _requestRepo;
        private readonly IRequestOfferRepoInterface _offerRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMemoryCache _memoryCache;

        public CustomerController(
            UserManager<ApplicationUser> userManager,
            ICustomerRepoInterface customerRepo,
            IServiceRepoInterface serviceRepo,
            IRequestRepoInterface requestRepo,
            IRequestOfferRepoInterface offerRepo,
            IHubContext<OfferHub> hubContext, IMemoryCache memoryCache)
        {
            _userManager = userManager;
            _customerRepo = customerRepo;
            _serviceRepo = serviceRepo;
            _requestRepo = requestRepo;
            _offerRepo = offerRepo;
            _hubContext = hubContext;
            _memoryCache = memoryCache;
        }

        public async Task<IActionResult> Home()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            Customer c = _customerRepo.GetById(user.Id);

            return View(c);
        }

        public async Task<IActionResult> Offers(int requestId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var customer = _customerRepo.GetById(user.Id);

            if (customer == null)
                return NotFound();

            var request = _requestRepo.GetRequestById(requestId.ToString());

            if (request == null || request.CustomerId != customer.Id)
                return NotFound();

            var offers = _offerRepo.GetOffersByRequestId(requestId);

            ViewBag.RequestId = requestId;

            return View(offers);
        }

        public IActionResult Profile()
        {
            return View();
        }

        public IActionResult MaintenanceServices()
        {
            HttpContext.Session.SetString("LastVisitedPage", "Maintenance Services");
            var services = _memoryCache.GetOrCreate("MaintenanceServices", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                return _serviceRepo.GetServicesByType("Maintenance");
            });

            return View(services);
        }

        public IActionResult CleaningServices()
        {
            HttpContext.Session.SetString("LastVisitedPage", "Cleaning Services");

            var services = _memoryCache.GetOrCreate("CleaningServices", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                return _serviceRepo.GetServicesByType("Cleaning");
            });

            return View(services);
        }

        public IActionResult ConstructionServices()
        {
            HttpContext.Session.SetString("LastVisitedPage", "Construction Services");
            var services = _memoryCache.GetOrCreate("ConstructionServices", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                return _serviceRepo.GetServicesByType("Construction");
            });

            return View(services);
        }

        [HttpGet]
        public IActionResult CreateRequest(int serviceId)
        {
            var service = _serviceRepo.GetById(serviceId.ToString());

            if (service == null)
                return NotFound();

            var request = new ServiceRequest
            {
                ServiceId = serviceId
            };

            ViewBag.ServiceName = service.ServiceName;

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    if (error.Value.Errors.Count > 0)
                    {
                        Console.WriteLine("Property: " + error.Key);

                        foreach (var e in error.Value.Errors)
                        {
                            Console.WriteLine("Error: " + e.ErrorMessage);
                        }
                    }
                }

                var service = _serviceRepo.GetById(
                    request.ServiceId.ToString());

                ViewBag.ServiceName = service?.ServiceName;

                return View(request);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var customer = _customerRepo.GetById(user.Id);

            if (customer == null)
                return NotFound();

            request.CustomerId = customer.Id;
            request.Status = "Pending";
            request.CreatedAt = DateTime.Now;

            _requestRepo.AddRequest(request);

            return RedirectToAction("Home");
        }

        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var customer = _customerRepo.GetById(user.Id);

            if (customer == null)
                return NotFound();

            var bookings = _requestRepo.GetBookingsByCustomerId(customer.Id);

            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectOffer(int offerId, int requestId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var customer = _customerRepo.GetById(user.Id);

            if (customer == null)
                return NotFound();

            var request = _requestRepo.GetRequestById(requestId.ToString());

            if (request == null || request.CustomerId != customer.Id)
                return NotFound();

            if (request.Status != "Pending")
                return BadRequest("This request is no longer pending.");

            if (!_offerRepo.OfferBelongsToRequest(offerId, requestId))
                return NotFound();

            var workerUserId =
                _offerRepo.GetWorkerUserIdByOfferId(offerId, requestId);

            if (string.IsNullOrEmpty(workerUserId))
                return NotFound();

            _offerRepo.UpdateOfferStatus(offerId, "Rejected");

            await _hubContext.Clients.User(workerUserId)
                .SendAsync("OfferRejected", "Your offer has been rejected.");

            return RedirectToAction("Offers", new { requestId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptOffer(int offerId, int requestId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var customer = _customerRepo.GetById(user.Id);

            if (customer == null)
                return NotFound();

            var request = _requestRepo.GetRequestById(requestId.ToString());

            if (request == null || request.CustomerId != customer.Id)
                return NotFound();

            if (request.Status != "Pending")
                return BadRequest("This request is no longer pending.");

            if (!_offerRepo.OfferBelongsToRequest(offerId, requestId))
                return NotFound();

            var workerUserId =
                _offerRepo.GetWorkerUserIdByOfferId(offerId, requestId);

            if (string.IsNullOrEmpty(workerUserId))
                return NotFound();

            _offerRepo.AcceptOffer(offerId, requestId);

            await _hubContext.Clients.User(workerUserId)
                .SendAsync("OfferAccepted", "Your offer has been accepted!");

            return RedirectToAction("Offers", new { requestId });
        }

        public async Task<IActionResult> Requests()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var customer = _customerRepo.GetById(user.Id);

            if (customer == null)
                return NotFound();

            var requests = _requestRepo.GetRequestsByCustomerId(customer.Id);

            return View(requests);
        }
    }
}



//using Humanizer;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;
//using SkillLinkApp.Data;
//using SkillLinkApp.Hubs;
//using SkillLinkApp.Models;
//using SkillLinkApp.Models.Interface;
//using SkillLinkApp.Models.Repository;
//namespace SkillLinkApp.Controllers
//{
//    [Authorize(Roles = "Customer")]
//    public class CustomerController : Controller
//    {
//        private readonly IHubContext<OfferHub> _hubContext;
//        private readonly ICustomerRepoInterface _customerRepo;
//        private readonly IServiceRepoInterface _serviceRepo;
//        private readonly IRequestRepoInterface _requestRepo;
//        private readonly IRequestOfferRepoInterface _offerRepo;
//        private readonly UserManager<ApplicationUser> _userManager;

//        public CustomerController(
//     UserManager<ApplicationUser> userManager,
//     ICustomerRepoInterface customerRepo,
//     IServiceRepoInterface serviceRepo,
//     IRequestRepoInterface requestRepo,
//     IRequestOfferRepoInterface offerRepo, IHubContext<OfferHub> hubContext)
//        {
//            _userManager = userManager;
//            _customerRepo = customerRepo;
//            _serviceRepo = serviceRepo;
//            _requestRepo = requestRepo;
//            _offerRepo = offerRepo;
//            _hubContext = hubContext;
//        }
//        public async Task<IActionResult> Home()
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//            {
//                return RedirectToAction("Index", "Home");
//            }


//            Customer c = _customerRepo.GetCustomerById(user.Id);

//            return View(c);
//        }
//        public async Task<IActionResult> Offers(int requestId)
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var customer = _customerRepo.GetCustomerById(user.Id);

//            if (customer == null)
//                return NotFound();

//            var request = _requestRepo.GetRequestById(requestId.ToString());

//            if (request == null || request.CustomerId != customer.Id)
//                return NotFound();

//            var offers = _offerRepo.GetOffersByRequestId(requestId);

//            ViewBag.RequestId = requestId;

//            return View(offers);
//        }
//        public IActionResult Profile()
//        {
//            return View();
//        }

//        public IActionResult MaintenanceServices()
//        {
//            var services = _serviceRepo.GetServicesByType("Maintenance");

//            return View(services);
//        }

//        public IActionResult CleaningServices()
//        {
//            var services = _serviceRepo.GetServicesByType("Cleaning");

//            return View(services);
//        }

//        public IActionResult ConstructionServices()
//        {
//            var services = _serviceRepo.GetServicesByType("Construction");

//            return View(services);
//        }
//        [HttpGet]
//        public IActionResult CreateRequest(int serviceId)
//        {
//            var service = _serviceRepo.GetServiceById(serviceId.ToString());

//            if (service == null)
//            {
//                return NotFound();
//            }

//            var request = new ServiceRequest
//            {
//                ServiceId = serviceId
//            };

//            ViewBag.ServiceName = service.ServiceName;

//            return View(request);
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CreateRequest(ServiceRequest request)
//        {
//            if (!ModelState.IsValid)
//            {
//                foreach (var error in ModelState)
//                {
//                    if (error.Value.Errors.Count > 0)
//                    {
//                        Console.WriteLine("Property: " + error.Key);

//                        foreach (var e in error.Value.Errors)
//                        {
//                            Console.WriteLine("Error: " + e.ErrorMessage);
//                        }
//                    }
//                }

//                var service = _serviceRepo.GetServiceById(request.ServiceId.ToString());
//                ViewBag.ServiceName = service?.ServiceName;

//                return View(request);
//            }

//            // Get the currently logged-in user
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            // Get the customer's record
//            var customer = _customerRepo.GetCustomerById(user.Id);

//            if (customer == null)
//            {
//                return NotFound();
//            }

//            // Assign values automatically
//            request.CustomerId = customer.Id;
//            request.Status = "Pending";
//            request.CreatedAt = DateTime.Now;

//            // Save through the repository
//            _requestRepo.AddRequest(request);

//            return RedirectToAction("Home");
//        }
//        public async Task<IActionResult> MyBookings()
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var customer = _customerRepo.GetCustomerById(user.Id);

//            if (customer == null)
//                return NotFound();

//            var bookings = _requestRepo.GetBookingsByCustomerId(customer.Id);

//            return View(bookings);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> RejectOffer(int offerId, int requestId)
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var customer = _customerRepo.GetCustomerById(user.Id);

//            if (customer == null)
//                return NotFound();

//            var request = _requestRepo.GetRequestById(requestId.ToString());

//            if (request == null || request.CustomerId != customer.Id)
//                return NotFound();

//            if (request.Status != "Pending")
//                return BadRequest("This request is no longer pending.");

//            if (!_offerRepo.OfferBelongsToRequest(offerId, requestId))
//                return NotFound();

//            // Get provider's Identity UserId
//            var workerUserId =
//                _offerRepo.GetWorkerUserIdByOfferId(offerId, requestId);

//            if (string.IsNullOrEmpty(workerUserId))
//                return NotFound();

//            // Update offer status
//            _offerRepo.UpdateOfferStatus(offerId, "Rejected");

//            // Notify the provider
//            await _hubContext.Clients.User(workerUserId)
//                .SendAsync("OfferRejected", "Your offer has been rejected.");

//            return RedirectToAction("Offers", new { requestId });
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> AcceptOffer(int offerId, int requestId)
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var customer = _customerRepo.GetCustomerById(user.Id);

//            if (customer == null)
//                return NotFound();

//            var request = _requestRepo.GetRequestById(requestId.ToString());

//            if (request == null || request.CustomerId != customer.Id)
//                return NotFound();

//            if (request.Status != "Pending")
//                return BadRequest("This request is no longer pending.");

//            if (!_offerRepo.OfferBelongsToRequest(offerId, requestId))
//                return NotFound();

//            // Get provider's Identity UserId
//            var workerUserId =
//                _offerRepo.GetWorkerUserIdByOfferId(offerId, requestId);

//            if (string.IsNullOrEmpty(workerUserId))
//                return NotFound();

//            // Update offer and request in database
//            _offerRepo.AcceptOffer(offerId, requestId);

//            // Notify the selected provider
//            await _hubContext.Clients.User(workerUserId)
//                .SendAsync("OfferAccepted", "Your offer has been accepted!");

//            return RedirectToAction("Offers", new { requestId });
//        }

//        public async Task<IActionResult> Requests()
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Login", "Account");

//            var customer = _customerRepo.GetCustomerById(user.Id);

//            if (customer == null)
//                return NotFound();

//            var requests = _requestRepo.GetRequestsByCustomerId(customer.Id);

//            return View(requests);
//        }
//    }


//}
