namespace Application.Dtos.User
{
    public class LoginResultDto
    {
        public int UserId { get; set; }
        public string? StripeCostumerId { get; set; }
        public string UserName { get; set; }
        public string email { get; set; }
        public string role { get; set; }
    }
}
