namespace SkillLinkApp.Models
{
    public class WorkerStatsViewModel
    {
        public int TotalBookings { get; set; }

        public int PendingRequests { get; set; }

        public int CompletedJobs { get; set; }

        public decimal? CustomerRating { get; set; }
    }
}