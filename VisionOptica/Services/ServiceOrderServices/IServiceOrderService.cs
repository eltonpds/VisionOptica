using VisionOptica.Model;

namespace VisionOptica.Services.ServiceOrderServices
{
    public interface IServiceOrderService
    {
        Task InitializeAsync();
        Task<IEnumerable<ServiceOrder>>GetServiceOrdersAsync();
        Task<IEnumerable<ServiceOrder>>GetServiceOrdersByOrderNumberAsync(int orderNumber);
        Task<int> GenerateAndVerifyIfServiceOrderNumberExistsAsync();
        Task<int> CreateServiceOrderAsync(ServiceOrder serviceOrder);
        Task<int> DeleteServiceOrderAsync(ServiceOrder serviceOrder);
        Task<int> UpdateServiceOrderAsync(ServiceOrder serviceOrder);
    }
}
