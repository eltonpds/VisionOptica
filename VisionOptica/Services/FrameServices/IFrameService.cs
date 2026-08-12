namespace VisionOptica.Services.FrameServices
{
    public interface IFrameService
    {
        Task InitializeAsync();
        Task<IEnumerable<VisionOptica.Model.Frame>> GetFramesAsync();
        Task<IEnumerable<VisionOptica.Model.Frame>> GetFrameByNameAsync(string name);
        Task<int> CreateFrameAsync(VisionOptica.Model.Frame frame);
        Task<int> DeleteFrameAsync(VisionOptica.Model.Frame frame);
        Task<int> UpdateFrameAsync(VisionOptica.Model.Frame frame);
    }
}
