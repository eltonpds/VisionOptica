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

        public async Task<bool> LoginAsync(string username, string typedPassword)
        {
            User user = await _dbConnection.Table<User>().Where(x => x.Username.Equals(username)).FirstOrDefaultAsync();

            if (user is not null)
            {
                bool isConfirmed = await SecurityServiceProvider.VerifyUserPasswordWithTypedPassword(user.Password, typedPassword);

                if (isConfirmed is false)
                    return false;

                await SaveUserSessionAsync(user);
                await Shell.Current.GoToAsync("///home", animate: true);

                return true;
            }
            else
                return false;
        }

        public async Task LogoutAsync()
        {
            SecureStorage.Default.Remove("logged_user");
            SecureStorage.Default.Remove("auth_token");
            await Shell.Current.GoToAsync("//login");
        }

        public async Task<string?> GetTokenAsync()
        {
            return await SecureStorage.Default.GetAsync("auth_token");
        }

        public async Task SaveUserSessionAsync(User user)
        {
            var token = await JWToken.GenerateJwtTokenAsync(user);
            var userJson = JsonSerializer.Serialize(user.Username);

            await SecureStorage.Default.SetAsync("logged_user", userJson);
            await SecureStorage.Default.SetAsync("auth_token", token);
        }
    }
}
