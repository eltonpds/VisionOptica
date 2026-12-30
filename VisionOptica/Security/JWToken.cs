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
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.MobilePhone, user.Telefon)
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

        internal static async Task<string> GetUserNameAsync()
        {
            var token = await SecureStorage.Default.GetAsync("auth_token");

            if (string.IsNullOrWhiteSpace(token))
                return (null);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var id = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier || c.Type == "nameid" || c.Type == "sub")?.Value;

            var username = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Name || c.Type == "unique_name" || c.Type == "name")?.Value;

            return username;
        }

        internal static async Task<User> GetLoggedUserDataAsync()
        {
            var token = await SecureStorage.Default.GetAsync("auth_token");

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var name = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Name)?.Value;

            var telefon = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.MobilePhone)?.Value;

            var loggedUserData = new User
            {
                Name = name,
                Telefon = telefon
            };

            return loggedUserData;
        }

        internal static async Task<bool> IsTokenExpiredAsync()
        {
            var token = await SecureStorage.Default.GetAsync("auth_token");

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
