using System.Reflection.Metadata.Ecma335;

namespace Talabat.API.Controllers
{
    public class RegisterDto
    {
        public string DisplayName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        public string Password { get; set; }


    }
}
