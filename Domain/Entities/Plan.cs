using Domain.Enums;

namespace Domain.Entities
{
    public class Plan
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string StripeProductId { get; set; }
        public string StripePriceId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public int TrialDays { get; set; }
        public Intervals Interval { get; set; }
        public bool IsActive { get; set; } = true;
        public virtual ICollection<Subscrption> Subscrptions { get; set; } = new List<Subscrption>();
    }
}
