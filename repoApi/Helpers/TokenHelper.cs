using Microsoft.IdentityModel.Tokens;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace repoApi.Helpers
{
    public static class TokenHelper
    {
        private static readonly string SecretKey = ConfigurationManager.AppSettings["JwtSecretKey"]; // keep safe
        private static readonly string Issuer = ConfigurationManager.AppSettings["Issuer"];
        private static readonly string Audience = ConfigurationManager.AppSettings["Audience"];

        public static string GenerateToken()
        {
            
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("role", "frontend"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(10), // use UTC
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
