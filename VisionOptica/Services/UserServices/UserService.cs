using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.UserServices
{
    public class UserService : IUserService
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

        public async Task<int> CreateUserAsync(User user)
        {
            return await _dbConnection.InsertAsync(user);
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            User user = await _dbConnection.Table<User>().Where(x => x.Id.Equals(id)).FirstOrDefaultAsync();
            return user;
        }

        public async Task<User> GetUserByNameAndUsernameAsync(string name, string username)
        {
            User user = await _dbConnection.Table<User>().Where(x => x.Name.Equals(name) && x.Username.Equals(username)).FirstOrDefaultAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetUserByNameAsync(string name)
        {
            var user = await _dbConnection.Table<User>().Where(x => x.Name.Contains(name)).ToListAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await _dbConnection.Table<User>().OrderBy(o => o.Name).ToListAsync();
        }

        public async Task<int> UpdateUserAsync(User user)
        {
            return await _dbConnection.UpdateAsync(user);
        }

        public async Task<int> DeleteUserAsync(User user)
        {
            return await _dbConnection.DeleteAsync(user);
        }
    }
}
