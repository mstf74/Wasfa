namespace Application.Dtos.Stripe
{
    public class StripeSubsriptionRequestDto
    {
        public string? StripecustomerId { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string StripePriceId { get; set; }
    }
}
