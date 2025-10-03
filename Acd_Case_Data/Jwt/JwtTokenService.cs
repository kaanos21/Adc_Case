using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Adc_Case_Domain.Entities;

namespace Acd_Case_Data.Jwt
{
    public class JwtTokenService
    {
        private readonly string _secretKey = "super_secredfghmnjşdfknjdlfıjkudflıuhnlşıudknjdfjnlıtuukdrglurtduıııııııogluıoterhprtjhogıurhyto45uıt_key_123"; // Config'te tut

        public string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role) 
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "yourapp",
                audience: "yourapp",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
