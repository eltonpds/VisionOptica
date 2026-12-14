using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using VisionOptica.Model;

namespace VisionOptica.Security
{
    internal class JWToken
    {
        public static async Task<string> GenerateJwtTokenAsync(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), 
                new Claim(ClaimTypes.UserData, user.Username)                            
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(user.Password));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                audience: "visionOptica",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        internal static bool IsTokenExpired()
        {
            var token = SecureStorage.Default.GetAsync("auth_token").ToString();

            if (string.IsNullOrWhiteSpace(token))
                return true;

            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
                return true;

            var jwtToken = handler.ReadJwtToken(token);

            return jwtToken.ValidTo <= DateTime.UtcNow.AddSeconds(30);
        }
    }
}
