using VisionOptica.Model;

namespace VisionOptica.Services.LensServices
{
    public interface ILensService
    {
        Task InitializeAsync();
        Task<IEnumerable<Lens>> GetLenssAsync();
        Task<IEnumerable<Lens>> GetLensByNameAsync(string name);
        Task<int> CreateLensAsync(Lens lens);
        Task<int> DeleteLensAsync(Lens lens);
        Task<int> UpdateLensAsync(Lens lens);
    }
}
