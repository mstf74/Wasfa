namespace Domain.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = Guid.NewGuid().ToString();
        public string JwtTokenId { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryDate { get; set; }
        public bool Used { get; set; } = false;
        public bool Revoked { get; set; } = false;
        public int UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
