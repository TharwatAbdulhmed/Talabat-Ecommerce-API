using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Talabat_Core.Identitiy;
using Talabat_Core.ServicesContract;

namespace Talabat_Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<string> CreateTokenAsync(AppUser user,UserManager<AppUser> userManager)
        {

            //token Include 3 parts (Header , Payload , Signature(SecurtiyKey))
            //1): Parivate Claime
            var AuthClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName,user.UserName),
                //if add more claims the security increase
                
            };
            //if you need add Role You Need Obj from UserManager --> add in interface parameter
            var userRoles = await userManager.GetRolesAsync(user);
            foreach (var role in userRoles)
            {
                AuthClaims.Add(new Claim(ClaimTypes.Role, role));
            }
            // Here You End Private Claims
            //2): Security Key
            //make SecurityKey Dynamic if you need change in app Setting
            //have problem this key take array of byte that can't convert from string to byte
            var AuthKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecurityKey"]));
            //Here you Finish SecurityKey

            //3):make Register Claims and SecurityAlgoritem
            //f:need make valut to all Claims Using (ValidAudience , ValidIssure , DurationInDays(ExpireToken)) inAppSetting

            //4):than make Token Obj
            var Token = new JwtSecurityToken(
                audience: _configuration["JWT:ValidAudience"],
                issuer: _configuration["JWT:ValidIssuer"],
                expires: DateTime.UtcNow.AddDays(double.Parse(_configuration["JWT:DurationInDays"])),
                claims: AuthClaims,
                signingCredentials: new SigningCredentials(AuthKey, SecurityAlgorithms.HmacSha256Signature)
                );
            //5): StartMakeToken
            return new JwtSecurityTokenHandler().WriteToken(Token);
            //here finish Token////////

        }
    }
}
