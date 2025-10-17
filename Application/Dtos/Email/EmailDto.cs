using System.Runtime.CompilerServices;

namespace Application.Dtos.Email
{
    public class VerfivationEmailDto
    {
        public string toEmail { get; set; }
        public string userName { get; set; }
        public int userId { get; set; }
        public string verificationLink { get; set; }
        public string subject { get; set; }
        public string template { get; set; }
    }
}
