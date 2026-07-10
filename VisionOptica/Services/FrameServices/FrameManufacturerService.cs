
using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.FrameManufacturerServices
{
    public class FrameManufacturerService : IFrameManufacturerService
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
                await _dbConnection.CreateTableAsync<FrameManufacturer>();
            }
        }

        public async Task<IEnumerable<FrameManufacturer>> GetFrameManufacturersAsync()
        {
            return await _dbConnection.Table<FrameManufacturer>().ToListAsync();
        }

        public async Task<IEnumerable<FrameManufacturer>> GetFrameManufacturerByNameAsync(string name)
        {
            var frame = await _dbConnection.Table<FrameManufacturer>().Where(x => x.Name.Contains(name)).ToListAsync();
            return frame;
        }

        public async Task<int> CreateFrameManufacturerAsync(FrameManufacturer frame)
        {
            return await _dbConnection.InsertAsync(frame);
        }

        public async Task<int> UpdateFrameManufacturerAsync(FrameManufacturer frame)
        {
            return await _dbConnection.UpdateAsync(frame);
        }

        public async Task<int> DeleteFrameManufacturerAsync(FrameManufacturer frame)
        {
            return await _dbConnection.DeleteAsync(frame);
        }
    }
}
