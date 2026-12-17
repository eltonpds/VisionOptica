using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.PaymentOptionsServices
{
    public class PaymentOptionsService : IPaymentOptionsService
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
                await _dbConnection.CreateTableAsync<PaymentOption>();
            }
        }

        public async Task<IEnumerable<PaymentOption>> GetPaymentOptionsAsync()
        {
            var paymentOptions = await _dbConnection.Table<PaymentOption>().ToListAsync();
            return paymentOptions;
        }

        public async Task<int> CreatePaymentOptionAsync(PaymentOption paymentOption)
        {
            return await _dbConnection.InsertAsync(paymentOption);
        }

        public async Task<IEnumerable<PaymentOption>> GetPaymentOptionsByServiceOrderIDAsync(int orderNumberId)
        {
            var paymentOptions = await _dbConnection.Table<PaymentOption>().Where(x => x.ServiceOrderId.Equals(orderNumberId)).ToListAsync();
            return paymentOptions;
        }
    }
}
