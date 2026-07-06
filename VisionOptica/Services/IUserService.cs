using VisionOptica.Model;

namespace VisionOptica.Services
{
    public interface IUserService
    {
        Task InitializeAsync();
        Task<IEnumerable<User>>GetUsersAsync();
        Task<IEnumerable<User>>GetUserByNameAsync(string name);
        Task<int> CreateUserAsync(User user);
        Task<int> DeleteUserAsync(User user);
        Task<int> UpdateUserAsync(User user);
    }
}
