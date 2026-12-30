using VisionOptica.Model;

namespace VisionOptica.Services.UserServices
{
    public interface IUserService
    {
        Task InitializeAsync();
        Task<IEnumerable<User>>GetUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task<User>GetUserByNameAndUsernameAsync(string name, string username);
        Task<IEnumerable<User>>GetUserByNameAsync(string name);
        Task<int> CreateUserAsync(User user);
        Task<int> DeleteUserAsync(User user);
        Task<int> UpdateUserAsync(User user);
    }
}
