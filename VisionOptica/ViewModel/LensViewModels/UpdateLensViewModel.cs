using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.LensServices;

namespace VisionOptica.ViewModel.LensViewModels
{
    [QueryProperty(nameof(Lens), "LensObject")]
    public partial class UpdateLensViewModel : ObservableObject
    {
        private readonly ILensService _lensService;
        private readonly ILensManufacturerService _lensManufacturerService;
        private LensManufacturer _selectedLensManufacturer { get; set; } = new();

        [ObservableProperty]
        private Lens _lens;
        public ObservableCollection<LensManufacturer> LensManufacturerList { get; set; } = new();

        public LensManufacturer SelectedLensManufacturer
        {
            get => _selectedLensManufacturer;
            set
            {
                if (_selectedLensManufacturer != value)
                {
                    _selectedLensManufacturer = value;
                    OnPropertyChanged();
                }
            }
        }

        public UpdateLensViewModel(ILensService lensService, ILensManufacturerService lensManufacturerService)
        {
            _lensService = lensService;
            _lensManufacturerService = lensManufacturerService;
        }

        [RelayCommand]
        private async Task UpdateLens()
        {
            if (!string.IsNullOrEmpty(Lens.Name))
            {
                await _lensService.InitializeAsync();
                await _lensService.UpdateLensAsync(_lens);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
            }
        }

        [RelayCommand]
        public async Task GetLensManufacturersForUpdateLens()
        {
            LensManufacturerList.Clear();

            try
            {
                await _lensManufacturerService.InitializeAsync();
                var lensManufacturers = await _lensManufacturerService.GetLensManufacturersForLensAsync();

                if (lensManufacturers.Any())
                {
                    foreach (var lensManufacturer in lensManufacturers)
                    {
                        LensManufacturerList.Add(lensManufacturer);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private void PrepareLensToShowDisplay(Lens lens)
        {
            lens.ItIsSolar = lens.SunLens ? true : false;
        }
    }
}
