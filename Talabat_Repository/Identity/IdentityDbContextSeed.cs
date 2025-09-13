using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Talabat_Core.Identitiy;

namespace Talabat_Repository.Identity
{
    public static class IdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<AppUser> userManager)
        {
            if(!userManager.Users.Any())
            {
                var Users = new AppUser()
                {
                    DisplayName = "Tharwat",
                    Email = "tharwat11@gmail.com",
                    UserName = "tharwat",
                    PhoneNumber = "1234567890"
                };
                await userManager.CreateAsync(Users,"P@ssw0rd");
                   

                
            }
        }
    }
}
