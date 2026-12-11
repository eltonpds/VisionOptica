using System.Security.Cryptography;
using System.Text;
using VisionOptica.Model;

namespace VisionOptica.Security
{
    internal class SecurityServiceProvider
    {
        private const int iterator = 100000;
        private const int outputLength = 64;
        private const int constantSalt = 16;

        internal static async Task<User> CreateSaltAndEncryptPasswordAsync(User user)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(constantSalt);

            var encryptedPassword = Rfc2898DeriveBytes.Pbkdf2(user.Password, salt, iterator, HashAlgorithmName.SHA256, outputLength);

            user.Salt = Convert.ToBase64String(salt);
            user.Password = Convert.ToBase64String(encryptedPassword);
            return user;
        }

        internal static async Task<string> EncryptPasswordWithUserSalt(string password, string userSalt)
        {
            byte[] salt = Convert.FromBase64String(userSalt);

            var hashedPassword = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterator, HashAlgorithmName.SHA256, outputLength);

            return Convert.ToBase64String(hashedPassword);
        }
    }
}
