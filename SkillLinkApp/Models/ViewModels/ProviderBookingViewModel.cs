
namespace SkillLinkApp.Models
{
    public class ProviderBookingViewModel
    {
        public int RequestId { get; set; }

        public string ServiceName { get; set; }

        public string Description { get; set; }

        public string ServiceAddress { get; set; }

        public DateTime? PreferredDate { get; set; }

        public TimeSpan? PreferredTime { get; set; }

        public DateTime CreatedAt { get; set; }

        public string BookingStatus { get; set; }

        public string CustomerName { get; set; }

        public string CustomerPhone { get; set; }

        public string CustomerCity { get; set; }

        public string CustomerCountry { get; set; }

        public decimal PriceOffer { get; set; }

        public string? Message { get; set; }
    }
}
