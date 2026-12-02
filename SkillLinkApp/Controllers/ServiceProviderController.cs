
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SkillLinkApp.Data;
using SkillLinkApp.Hubs;
using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;

namespace SkillLinkApp.Controllers
{
    [Authorize(Roles = "ServiceProvider")]
    public class ServiceProviderController : Controller
    {
        private readonly IWorkerRepoInterface _workerRepo;
        private readonly IHubContext<OfferHub> _hubContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRequestRepoInterface _requestRepo;
        private readonly IRequestOfferRepoInterface _offerRepo;

        public ServiceProviderController(
            UserManager<ApplicationUser> userManager,
            IWorkerRepoInterface workerRepo,
            IRequestRepoInterface requestRepo,
            IRequestOfferRepoInterface offerRepo,
            IHubContext<OfferHub> hubContext)
        {
            _userManager = userManager;
            _workerRepo = workerRepo;
            _requestRepo = requestRepo;
            _offerRepo = offerRepo;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Home()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            Worker w = _workerRepo.GetById(user.Id);

            return View(w);
        }

        public async Task<IActionResult> Requests()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var worker = _workerRepo.GetById(user.Id);

            if (worker == null)
                return NotFound();

            var requests = _requestRepo.GetPendingRequestsByService(
                worker.ServiceCategory, worker.Id);

            return View(requests);
        }

        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var worker = _workerRepo.GetById(user.Id);

            if (worker == null)
                return NotFound();

            var bookings = _requestRepo.GetBookingsByWorkerId(worker.Id);

            return View(bookings);
        }

        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GenerateOffer(int requestId)
        {
            var request = _requestRepo.GetRequestById(requestId.ToString());

            if (request == null)
                return NotFound();

            var model = new GenerateOfferViewModel
            {
                RequestId = request.Id,
                ServiceName = request.ServiceName,
                PreferredDate = request.PreferredDate,
                PreferredTime = request.PreferredTime
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateOffer(GenerateOfferViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Index", "Home");

            var worker = _workerRepo.GetById(user.Id);

            if (worker == null)
                return NotFound();

            var request = _requestRepo.GetRequestById(model.RequestId.ToString());

            if (request == null)
                return NotFound();

            if (request.Status != "Pending")
                return BadRequest("This request is no longer available.");

            if (request.ServiceName != worker.ServiceCategory)
                return Forbid();

            // Get the customer's Identity UserId
            var customerUserId =
                _requestRepo.GetCustomerUserIdByRequestId(model.RequestId);

            if (string.IsNullOrEmpty(customerUserId))
                return NotFound();

            var offer = new RequestOffer
            {
                RequestId = model.RequestId,
                WorkerId = worker.Id,
                PriceOffer = model.PriceOffer,
                ProposedTime = model.ProposedTime,
                EstimatedDuration = model.EstimatedDuration,
                Message = model.Message,
                Status = "Requested"
            };

            // Save offer in database
            _offerRepo.AddOffer(offer);

            // Send SignalR notification to this customer only
            await _hubContext.Clients.User(customerUserId)
                .SendAsync("ReceiveOffer", "A new offer has arrived!");

            return RedirectToAction("Requests");
        }
    }
}


//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using SkillLinkApp.Data;
//using SkillLinkApp.Models;
//using SkillLinkApp.Models.Interface;
//using Microsoft.AspNetCore.SignalR;
//using SkillLinkApp.Hubs;
//namespace SkillLinkApp.Controllers
//{
//    [Authorize(Roles = "ServiceProvider")]
//    public class ServiceProviderController : Controller
//    {

//        private readonly IWorkerRepoInterface _workerRepo;
//        private readonly IHubContext<OfferHub> _hubContext;
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly IRequestRepoInterface _requestRepo;
//        private readonly IRequestOfferRepoInterface _offerRepo;
//        public ServiceProviderController(
//     UserManager<ApplicationUser> userManager,
//     IWorkerRepoInterface workerRepo,
//     IRequestRepoInterface requestRepo,
//     IRequestOfferRepoInterface offerRepo,
//     IHubContext<OfferHub> hubContext)
//        {
//            _userManager = userManager;
//            _workerRepo = workerRepo;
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


//            Worker w = _workerRepo.GetWorkerById(user.Id);

//            return View(w);
//        }
//        public async Task<IActionResult> Requests()
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var worker = _workerRepo.GetWorkerById(user.Id);

//            if (worker == null)
//                return NotFound();

//            var requests = _requestRepo.GetPendingRequestsByService(
//                worker.ServiceCategory, worker.Id);

//            return View(requests);
//        }

//        public async Task<IActionResult> MyBookings()
//        {
//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var worker = _workerRepo.GetWorkerById(user.Id);

//            if (worker == null)
//                return NotFound();

//            var bookings = _requestRepo.GetBookingsByWorkerId(worker.Id);

//            return View(bookings);
//        }

//        public IActionResult Profile()
//        {
//            return View();
//        }

//        [HttpGet]
//        public IActionResult GenerateOffer(int requestId)
//        {
//            var request = _requestRepo.GetRequestById(requestId.ToString());

//            if (request == null)
//                return NotFound();

//            var model = new GenerateOfferViewModel
//            {
//                RequestId = request.Id,
//                ServiceName = request.ServiceName,
//                PreferredDate = request.PreferredDate,
//                PreferredTime = request.PreferredTime
//            };

//            return View(model);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> GenerateOffer(GenerateOfferViewModel model)
//        {
//            if (!ModelState.IsValid)
//            {
//                return View(model);
//            }

//            var user = await _userManager.GetUserAsync(User);

//            if (user == null)
//                return RedirectToAction("Index", "Home");

//            var worker = _workerRepo.GetWorkerById(user.Id);

//            if (worker == null)
//                return NotFound();

//            var request = _requestRepo.GetRequestById(model.RequestId.ToString());

//            if (request == null)
//                return NotFound();

//            if (request.Status != "Pending")
//                return BadRequest("This request is no longer available.");

//            if (request.ServiceName != worker.ServiceCategory)
//                return Forbid();

//            // Get the customer's Identity UserId
//            var customerUserId =
//                _requestRepo.GetCustomerUserIdByRequestId(model.RequestId);

//            if (string.IsNullOrEmpty(customerUserId))
//                return NotFound();

//            var offer = new RequestOffer
//            {
//                RequestId = model.RequestId,
//                WorkerId = worker.Id,
//                PriceOffer = model.PriceOffer,
//                ProposedTime = model.ProposedTime,
//                EstimatedDuration = model.EstimatedDuration,
//                Message = model.Message,
//                Status = "Requested"
//            };

//            // Save offer in database
//            _offerRepo.AddOffer(offer);

//            // Send SignalR notification to this customer only
//            await _hubContext.Clients.User(customerUserId)
//                .SendAsync("ReceiveOffer", "A new offer has arrived!");

//            return RedirectToAction("Requests");
//        }

//    }
//}
