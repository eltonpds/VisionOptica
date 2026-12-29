using SQLite;
using VisionOptica.Model;
using VisionOptica.Services.LensServices;

namespace VisionOptica.Services.LensManufacturerServices
{
    public class LensManufacturerService : ILensManufacturerService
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
                await _dbConnection.CreateTableAsync<LensManufacturer>();
            }
        }

        public async Task<IEnumerable<LensManufacturer>> GetLensManufacturersAsync()
        {
            return await _dbConnection.Table<LensManufacturer>().OrderBy(o => o.Name).ToListAsync();
        }

        public async Task<IEnumerable<LensManufacturer>> GetLensManufacturersForLensAsync()
        {
            return await _dbConnection.Table<LensManufacturer>().ToListAsync();
        }

        public async Task<IEnumerable<LensManufacturer>> GetLensManufacturerByNameAsync(string name)
        {
            var lensManufacturer = await _dbConnection.Table<LensManufacturer>().Where(x => x.Name.Contains(name)).ToListAsync();
            return lensManufacturer;
        }

        public async Task<int> CreateLensManufacturerAsync(LensManufacturer lensManufacturer)
        {
            return await _dbConnection.InsertAsync(lensManufacturer);
        }

        public async Task<int> UpdateLensManufacturerAsync(LensManufacturer lensManufacturer)
        {
            return await _dbConnection.UpdateAsync(lensManufacturer);
        }

        public async Task<int> DeleteLensManufacturerAsync(LensManufacturer lensManufacturer)
        {
            return await _dbConnection.DeleteAsync(lensManufacturer);
        }
    }
}
