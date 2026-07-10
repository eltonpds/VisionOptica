using VisionOptica.Model;

namespace VisionOptica.Services.LoginServices
{
    public interface ILoginService
    {
        Task InitializeAsync();
        Task<User> LoginAsync(string username, string password);
        Task LogoutAsync();
    }
}
