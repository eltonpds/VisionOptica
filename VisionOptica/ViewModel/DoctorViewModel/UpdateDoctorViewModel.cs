using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Services.DoctorServices;

namespace VisionOptica.ViewModel.DoctorViewModel
{
    [QueryProperty(nameof(Doctor), "DoctorObject")]
    [QueryProperty(nameof(SelectedState), "SelectedState")]
    public partial class UpdateDoctorViewModel : ObservableObject
    {
        private readonly IDoctorService _doctorService;

        [ObservableProperty]
        private Doctor _doctor;

        public ObservableCollection<string> MyUfList { get; }

        [ObservableProperty]
        private StateEnum _selectedState;

        public UpdateDoctorViewModel(IDoctorService doctorService)
        {
            _doctorService = doctorService;
            MyUfList = new ObservableCollection<string>(Enum.GetNames(typeof(StateEnum)));
        }

        [RelayCommand]
        private async Task UpdateDoctor(Doctor doctor)
        {
            if (!string.IsNullOrEmpty(Doctor.Name))
            {
                await _doctorService.InitializeAsync();

                _doctor.AdressNumber = ExtensionMethods.IfNoNumberReplaceWithNoNumberString(Doctor.AdressNumber);

                await _doctorService.UpdateDoctorAsync(_doctor);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
                    await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
        }
    }
}
