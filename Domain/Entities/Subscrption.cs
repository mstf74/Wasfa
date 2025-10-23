using Domain.Enums;

namespace Domain.Entities
{
    public class Subscrption
    {
        public int Id { get; set; }
        public int UserID { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string StripeSubscriptionId { get; set; }
        public Status Status { get; set; }
        public virtual ApplicationUser User { get; set; }
        public virtual Plan Plan { get; set; }
    }
}
