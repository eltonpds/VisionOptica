using VisionOptica.Model;

namespace VisionOptica.Services.ServiceOrderServices
{
    public interface IServiceOrderService
    {
        Task InitializeAsync();
        Task<IEnumerable<ServiceOrder>>GetServiceOrdersAsync();
        Task<IEnumerable<ServiceOrder>>GetServiceOrdersByOrderNumberAsync(int orderNumber);
        Task<int> GenerateAndVerifyIfServiceOrderNumberExistsAsync(int orderNumber = 0);
        Task<int> CreateServiceOrderAsync(ServiceOrder serviceOrder);
        Task<int> LogicallyDeleteServiceOrderCommand(ServiceOrder serviceOrder);
    }
}
