using SQLite;
using System.Text.Json;
using VisionOptica.Model;
using VisionOptica.Security;

namespace VisionOptica.Services.LoginServices
{
    public class LoginService : ILoginService
    {
        private SQLiteAsyncConnection _dbConnection;

        public async Task InitializeAsync()
        {
            await SetUpDb();
        }

        private async Task SetUpDb()
        {
            if (_dbConnection == null)
            {
                string dbPath = Path.Combine(Environment.
                GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VisionOpticaDB.db3");

                _dbConnection = new SQLiteAsyncConnection(dbPath);
                await _dbConnection.CreateTableAsync<User>();
            }
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            var salt = await _getSaltByUserAsync(username);
            string hashedPassword;

            if (salt.Length is not 0)
            {
                hashedPassword = await SecurityServiceProvider.EncryptPasswordWithUserSalt(password, salt);

                var user = await _dbConnection.Table<User>().Where(x => x.Username.Equals(username) && x.Password.Equals(hashedPassword)).FirstOrDefaultAsync();
                if (user is not null)
                {
                    await SaveUserSessionAsync(user, hashedPassword);
                    await Shell.Current.GoToAsync("///home", animate: true);

                    return true;
                }
                else
                    return false;
            }
            else
                return false;
        }

        private async Task<string> _getSaltByUserAsync(string username)
        {
            var user = await _dbConnection.Table<User>().Where(x => x.Username.Equals(username)).FirstOrDefaultAsync();

            return user.Salt;
        }

        public async Task LogoutAsync()
        {
            SecureStorage.Default.Remove("logged_user");
            SecureStorage.Default.Remove("auth_token");
            await Shell.Current.GoToAsync("//login");
        }

        public async Task<User?> GetUserSessionAsync()
        {
            var userJson = await SecureStorage.Default.GetAsync("logged_user");
            if (string.IsNullOrEmpty(userJson))
                return null;

            return JsonSerializer.Deserialize<User>(userJson);
        }

        public async Task SaveUserSessionAsync(User user, string token)
        {
            var userJson = JsonSerializer.Serialize(user);
            await SecureStorage.Default.SetAsync("logged_user", userJson);
            await SecureStorage.Default.SetAsync("auth_token", token);

        }
    }
}
