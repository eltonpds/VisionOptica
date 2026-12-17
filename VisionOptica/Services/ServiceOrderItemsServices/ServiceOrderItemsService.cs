using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.ServiceOrderItemsServices
{
    public class ServiceOrderItemsService : IServiceOrderItemsService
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
                await _dbConnection.CreateTableAsync<ServiceOrderItens>();
            }
        }

        public async Task<IEnumerable<ServiceOrderItens>> GetServiceOrderItemsAsync()
        {
            return await _dbConnection.Table<ServiceOrderItens>().ToListAsync();
        }

        public async Task<int> CreateServiceOrderItemsAsync(ServiceOrderItens serviceOrderItens)
        {
            return await _dbConnection.InsertAsync(serviceOrderItens);
        }

        public async Task<IEnumerable<ServiceOrderItens>> GetServiceOrderItemsByServiceOrderIDAsync(int serviceOrderID)
        {
            return await _dbConnection.Table<ServiceOrderItens>().Where(w => w.ServiceOrderId == serviceOrderID).ToListAsync();
        }
    }
}
