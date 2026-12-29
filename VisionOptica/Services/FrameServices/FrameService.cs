
using SQLite;

namespace VisionOptica.Services.FrameServices
{
    public class FrameService : IFrameService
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
                await _dbConnection.CreateTableAsync<VisionOptica.Model.Frame>();
            }
        }

        public async Task<IEnumerable<VisionOptica.Model.Frame>> GetFramesAsync()
        {
            return await _dbConnection.Table<VisionOptica.Model.Frame>().OrderBy(o => o.Name).ToListAsync();
        }

        public async Task<IEnumerable<VisionOptica.Model.Frame>> GetFrameByNameAsync(string name)
        {
            var frame = await _dbConnection.Table<VisionOptica.Model.Frame>().Where(x => x.Name.Contains(name)).ToListAsync();
            return frame;
        }

        public async Task<int> CreateFrameAsync(VisionOptica.Model.Frame frame)
        {
            return await _dbConnection.InsertAsync(frame);
        }

        public async Task<int> UpdateFrameAsync(VisionOptica.Model.Frame frame)
        {
            return await _dbConnection.UpdateAsync(frame);
        }

        public async Task<int> DeleteFrameAsync(VisionOptica.Model.Frame frame)
        {
            return await _dbConnection.DeleteAsync(frame);
        }
    }
}
