using VisionOptica.Model;

namespace VisionOptica.Services.FrameManufacturerServices
{
    public interface IFrameManufacturerService
    {
        Task InitializeAsync();
        Task<IEnumerable<FrameManufacturer>> GetFrameManufacturersAsync();
        Task<IEnumerable<FrameManufacturer>> GetFrameManufacturerByNameAsync(string name); 
        Task<int> CreateFrameManufacturerAsync(FrameManufacturer frame);
        Task<int> DeleteFrameManufacturerAsync(FrameManufacturer frame);
        Task<int> UpdateFrameManufacturerAsync(FrameManufacturer frame);
    }
}
