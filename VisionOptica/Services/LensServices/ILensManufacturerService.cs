using VisionOptica.Model;

namespace VisionOptica.Services.LensServices
{
    public interface ILensManufacturerService
    {
        Task InitializeAsync();
        Task<IEnumerable<LensManufacturer>> GetLensManufacturersAsync();
        Task<IEnumerable<LensManufacturer>> GetLensManufacturerByNameAsync(string name);
        Task<int> CreateLensManufacturerAsync(LensManufacturer lensManufacturer);
        Task<int> DeleteLensManufacturerAsync(LensManufacturer lensManufacturer);
        Task<int> UpdateLensManufacturerAsync(LensManufacturer lensManufacturer);
    }
}
