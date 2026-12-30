using Isopoh.Cryptography.Argon2;
using VisionOptica.Model;

namespace VisionOptica.Security
{
    internal class SecurityServiceProvider
    {
        internal static async Task<string> EncryptPassword(string typedPassword)
        {
            string hashedTypedPassword = Argon2.Hash(typedPassword);

            return hashedTypedPassword;
        }

        internal static async Task<bool> VerifyUserPasswordWithTypedPassword(string hashedPassword, string typedPassword)
        {
            bool isConfirmed = Argon2.Verify(hashedPassword, typedPassword);

            return isConfirmed;
        }

        internal static async Task<string> ResetPasswordAsync()
        {
            const string newPassword = "123456";

            string hashedTypedPassword = Argon2.Hash(newPassword);

            return hashedTypedPassword;
        }
    }
}
