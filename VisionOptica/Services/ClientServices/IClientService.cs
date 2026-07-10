using VisionOptica.Model;

namespace VisionOptica.Services.ClientServices
{
    public interface IClientService
    {
        Task InitializeAsync();
        Task<IEnumerable<Client>> GetClientsAsync();
        Task<IEnumerable<Client>> GetClientByNameAsync(string name);
        Task<int> CreateClientAsync(Client client);
        Task<int> DeleteClientAsync(Client client);
        Task<int> UpdateClientAsync(Client client);
    }
}
