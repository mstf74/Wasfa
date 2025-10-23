using Domain.Enums;

namespace Application.Dtos.Subscription
{
    public class SubscriptionRequestDto
    {
        public int UserID { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string StripeSubscriptionId { get; set; }
        public Status Status { get; set; }
    }
}
