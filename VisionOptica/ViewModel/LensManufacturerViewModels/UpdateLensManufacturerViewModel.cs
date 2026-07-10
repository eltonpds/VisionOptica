using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VisionOptica.Model;
using VisionOptica.Services.LensServices;

namespace VisionOptica.ViewModel.LensManufacturerViewModels
{
    [QueryProperty(nameof(LensManufacturer), "LensManufacturerObject")]
    public partial class UpdateLensManufacturerViewModel : ObservableObject
    {
        private readonly ILensManufacturerService _lensManufacturerService;

        [ObservableProperty]
        private LensManufacturer _lensManufacturer;

        public UpdateLensManufacturerViewModel(ILensManufacturerService lensManufacturerService)
        {
            _lensManufacturerService = lensManufacturerService;
        }

        [RelayCommand]
        private async Task UpdateLensManufacturer()
        {
            if (!string.IsNullOrEmpty(LensManufacturer.Name))
            {
                await _lensManufacturerService.InitializeAsync();
                await _lensManufacturerService.UpdateLensManufacturerAsync(_lensManufacturer);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
            }
        }
    }
}
