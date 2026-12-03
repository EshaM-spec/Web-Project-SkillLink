
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SkillLinkApp.Data;
using SkillLinkApp.Models;
using SkillLinkApp.Models.Interface;

namespace SkillLinkApp.ViewComponents
{
    public class WorkerStatsViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWorkerRepoInterface _workerRepo;
        private readonly IRequestRepoInterface _requestRepo;

        public WorkerStatsViewComponent(
            UserManager<ApplicationUser> userManager,
            IWorkerRepoInterface workerRepo,
            IRequestRepoInterface requestRepo)
        {
            _userManager = userManager;
            _workerRepo = workerRepo;
            _requestRepo = requestRepo;
        }

        public IViewComponentResult Invoke()
        {
            var userId = _userManager.GetUserId(HttpContext.User);

            var worker = _workerRepo.GetById(userId);

            if (worker == null)
            {
                return View(new WorkerStatsViewModel());
            }

            var bookings = _requestRepo.GetBookingsByWorkerId(worker.Id);

            var pendingRequests = _requestRepo.GetPendingRequestsByService(
                worker.ServiceCategory,
                worker.Id
            );

            var stats = new WorkerStatsViewModel
            {
                TotalBookings = bookings.Count,

                PendingRequests = pendingRequests.Count,

                CompletedJobs = bookings.Count(
                    b => b.BookingStatus == "Completed"
                ),

                CustomerRating = null
            };

            return View(stats);
        }
    }
}
