using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Services.DoctorServices;

namespace VisionOptica.ViewModel.DoctorViewModel
{
    public partial class DoctorViewModel: ObservableObject
    {
        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private string _adress;
        [ObservableProperty]
        private string _adressNumber;
        [ObservableProperty]
        private string _neighberhood;
        [ObservableProperty]
        private string _city;
        [ObservableProperty]
        private StateEnum _state;
        [ObservableProperty]
        private string _complement;
        [ObservableProperty]
        private string _referencePoint;

        private readonly IDoctorService _doctorService;

        public ObservableCollection<Doctor> Doctors { get; set; } =
        new ();

        public ObservableCollection<string> MyUfList { get; }

        [ObservableProperty]
        private StateEnum _selectedState;

        public DoctorViewModel(IDoctorService doctorService)
        {
            _doctorService = doctorService;
            MyUfList = new ObservableCollection<string>(Enum.GetNames(typeof(StateEnum)));
        }

        [RelayCommand]
        public async Task GetDoctors()
        {
            Doctors.Clear();

            try
            {
                await _doctorService.InitializeAsync();
                var doctors = await _doctorService.GetDoctorsAsync();

                if (doctors.Any())
                {
                    foreach (var doctor in doctors)
                    {
                        doctor.ReducedName = ExtensionMethods.ReduceFullNameToOnlyTwoWords(doctor.Name);
                        Doctors.Add(doctor);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task CreateDoctor()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    Doctor doctor = new()
                    {
                        Name = Name,
                        Adress = Adress,
                        AdressNumber = ExtensionMethods.IfNoNumberReplaceWithNoNumberString(AdressNumber),
                        Neighberhood = Neighberhood,
                        City = City,
                        State = SelectedState,
                        Complement = Complement,
                        ReferencePoint = ReferencePoint
                    };

                    await _doctorService.InitializeAsync();
                    await _doctorService.CreateDoctorAsync(doctor);
                    await _doctorService.GetDoctorsAsync();

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "Campos não preenchidos", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task UpdateDoctor(Doctor doctor) => await Shell.Current.GoToAsync("updateDoctorView", animate: true, new Dictionary<string, object>
        {
            {"DoctorObject", doctor },
            {"SelectedState", doctor.State }
        });

        [RelayCommand]
        private async Task DeleteDoctor(Doctor doctor)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão do usuário : \n\n \"{doctor.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    await _doctorService.InitializeAsync();
                    await _doctorService.DeleteDoctorAsync(doctor);
                    await GetDoctors();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }
    }
}
