using System.ComponentModel;
using Talabat_Core.Identitiy;

namespace Talabat.API.Dtos
{
    public class UserDto
    {
        public string DisplayName { get; set; }

        public string Email { get; set; }

        public string Token { get; set; }
    }
}
