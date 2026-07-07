using VisionOptica.Model;

namespace VisionOptica.Services
{
    public interface ILoginService
    {
        Task InitializeAsync();
        Task<User> LoginAsync(string username, string password);
        Task LogoutAsync();
    }
}
