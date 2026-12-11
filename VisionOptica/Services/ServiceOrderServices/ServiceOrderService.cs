using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.ServiceOrderServices
{
    public class ServiceOrderService : IServiceOrderService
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
                await _dbConnection.CreateTableAsync<ServiceOrder>();
            }
        }

        public async Task<IEnumerable<ServiceOrder>> GetServiceOrdersAsync()
        {
            return await _dbConnection.Table<ServiceOrder>().ToListAsync();
        }

        public async Task<int> CreateServiceOrderAsync(ServiceOrder serviceOrder)
        {
            return await _dbConnection.InsertAsync(serviceOrder);
        }

        public async Task<int> GenerateAndVerifyIfServiceOrderNumberExistsAsync()
        {
            int orderNumber;
            ServiceOrder serviceOrder;
            do
            {
                orderNumber = ExtensionMethods.CreateOrderNumber();
                serviceOrder = await _dbConnection.Table<ServiceOrder>().Where(x => x.OrderNumber.Equals(orderNumber)).FirstOrDefaultAsync();
            }
            while (serviceOrder is not null);

            return orderNumber;
        }

        public async Task<IEnumerable<ServiceOrder>> GetServiceOrdersByOrderNumberAsync(int orderNumber)
        {
            var serviceOrder = await _dbConnection.Table<ServiceOrder>().Where(x => x.OrderNumber.Equals(orderNumber)).ToListAsync();
            return serviceOrder;
        }

        public Task<int> UpdateServiceOrderAsync(ServiceOrder serviceOrder)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteServiceOrderAsync(ServiceOrder serviceOrder)
        {
            throw new NotImplementedException();
        }
    }
}
