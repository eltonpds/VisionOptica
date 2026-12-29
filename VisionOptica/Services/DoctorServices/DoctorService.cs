using SQLite;
using VisionOptica.Model;

namespace VisionOptica.Services.DoctorServices
{
    public class DoctorService : IDoctorService
    {
        private SQLiteAsyncConnection _dbConnection;

        public async Task InitializeAsync()
        {
            await SetUpDb();
        }

        private async Task SetUpDb()
        {
            if (_dbConnection is null)
            {
                string dbPath = Path.Combine(Environment.
                GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VisionOpticaDB.db3");

                _dbConnection = new SQLiteAsyncConnection(dbPath);
                await _dbConnection.CreateTableAsync<Doctor>();
            }
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsAsync()
        {
            return await _dbConnection.Table<Doctor>().OrderBy(o => o.Name).ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorByNameAsync(string name)
        {
            var doctor = await _dbConnection.Table<Doctor>().Where(x => x.Name.Contains(name)).ToListAsync();

            return doctor;
        }

        public async Task<int> CreateDoctorAsync(Doctor doctor)
        {
            return await _dbConnection.InsertAsync(doctor);
        }

        public async Task<int> UpdateDoctorAsync(Doctor doctor)
        {
            return await _dbConnection.UpdateAsync(doctor);
        }

        public async Task<int> DeleteDoctorAsync(Doctor doctor)
        {
            return await _dbConnection.DeleteAsync(doctor);
        }
    }
}
