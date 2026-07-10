using SQLite;
using VisionOptica.Model;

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

        public async Task<User> LoginAsync(string username, string password)
        {
            var user = await _dbConnection.Table<User>().Where(x => x.Username.Equals(username) && x.Password.Equals(password)).FirstOrDefaultAsync();

            return user;
        }

        public async Task LogoutAsync()
        {
            throw new NotImplementedException();
        }
    }
}
