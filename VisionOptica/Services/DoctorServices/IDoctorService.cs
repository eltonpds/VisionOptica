using VisionOptica.Model;

namespace VisionOptica.Services.DoctorServices
{
    public interface IDoctorService
    {
        Task InitializeAsync();
        Task<IEnumerable<Doctor>> GetDoctorsAsync();
        Task<IEnumerable<Doctor>> GetDoctorByNameAsync(string name);
        Task<int> CreateDoctorAsync(Doctor doctor);
        Task<int> UpdateDoctorAsync(Doctor doctor);
        Task<int> DeleteDoctorAsync(Doctor doctor);
    }
}
