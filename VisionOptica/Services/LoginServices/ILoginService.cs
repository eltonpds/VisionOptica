using VisionOptica.Model;

namespace VisionOptica.Services.LoginServices
{
    public interface ILoginService
    {
        Task InitializeAsync();
        Task<bool> LoginAsync(string username, string password);
        Task LogoutAsync();
        Task<string?> GetTokenAsync();
        Task SaveUserSessionAsync(User user);
    }
}
