using VisionOptica.Model;

namespace VisionOptica.Services.ServiceOrderItemsServices
{
    public interface IServiceOrderItemsService
    {
        Task InitializeAsync();
        Task<IEnumerable<ServiceOrderItens>> GetServiceOrderItemsAsync();
        Task<IEnumerable<ServiceOrderItens>> GetServiceOrderItemsByServiceOrderIDAsync(int orderNumberId);
        Task<int> CreateServiceOrderItemsAsync(ServiceOrderItens serviceOrderItens);
    }
}
