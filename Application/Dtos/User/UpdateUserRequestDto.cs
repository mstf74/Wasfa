namespace Application.Dtos.User
{
    public class UpdateUserRequestDto
    {
        public int id { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
