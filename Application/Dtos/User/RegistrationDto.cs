using Domain.Enums;

namespace Application.Dtos.User
{
    public class RegistrationDto
    {
        public string userName { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string phoneNumber { get; set; }
        public Roles Role { get; set; }
    }
}
