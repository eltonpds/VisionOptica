using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.LensServices
{
    public class LensService : ILensService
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
                await _dbConnection.CreateTableAsync<Lens>();
            }
        }

        public async Task<IEnumerable<Lens>> GetLenssAsync()
        {
            return await _dbConnection.Table<Lens>().OrderBy(o => o.Name).ToListAsync();
        }

        public async Task<IEnumerable<Lens>> GetLensByNameAsync(string name)
        {
            var lens = await _dbConnection.Table<Lens>().Where(x => x.Name.Contains(name)).ToListAsync();
            return lens;
        }

        public async Task<int> CreateLensAsync(Lens lens)
        {
            return await _dbConnection.InsertAsync(lens);
        }

        public async Task<int> UpdateLensAsync(Lens lens)
        {
            return await _dbConnection.UpdateAsync(lens);
        }

        public async Task<int> DeleteLensAsync(Lens lens)
        {
            return await _dbConnection.DeleteAsync(lens);
        }
    }
}
