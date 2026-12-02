using Microsoft.AspNetCore.Mvc;

namespace SkillLinkApp.ViewComponents
{
    public class WorkerStatsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}