using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.ClientServices
{
    public class ClientService : IClientService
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
                await _dbConnection.CreateTableAsync<Client>();
            }
        }

        public async Task<IEnumerable<Client>> GetClientsAsync()
        {
            return await _dbConnection.Table<Client>().OrderBy(o => o.Name).ToListAsync();
        }

        public async Task<IEnumerable<Client>> GetClientByNameAsync(string name)
        {
            var client = await _dbConnection.Table<Client>().Where(x => x.Name.Contains(name)).ToListAsync();
            return client;
        }

        public async Task<int> CreateClientAsync(Client client)
        {
            return await _dbConnection.InsertAsync(client);
        }

        public async Task<int> UpdateClientAsync(Client client)
        {
            return await _dbConnection.UpdateAsync(client);
        }

        public async Task<int> DeleteClientAsync(Client client)
        {
            return await _dbConnection.DeleteAsync(client);
        }
    }
}
