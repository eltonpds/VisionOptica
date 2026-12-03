using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.LensManufacturerServices;
using VisionOptica.Services.LensServices;

namespace VisionOptica.ViewModel.LensManufacturerViewModels
{
    public partial class LensManufacturerViewModel : ObservableObject
    {
        private readonly ILensManufacturerService _lensManufacturerService;
        public ObservableCollection<LensManufacturer> LensManufacturers { get; set; } = new();

        [ObservableProperty]
        private string _name;

        private LensManufacturer _lensManufacturerSelected;
        public LensManufacturer LensManufacturerSelected
        {
            get => _lensManufacturerSelected;
            set
            {
                if (SetProperty(ref _lensManufacturerSelected, value))
                {
                    if (value != null && GetLensManufacturerListForPickerCommand.CanExecute(value))
                    {
                        GetLensManufacturerListForPickerCommand.Execute(value);
                    }
                }
            }
        }

        public LensManufacturerViewModel()
        {
            LensManufacturers = new ObservableCollection<LensManufacturer>();
        }

        public LensManufacturerViewModel(ILensManufacturerService lensManufacturerService)
        {
            this._lensManufacturerService = lensManufacturerService;
        }

        [RelayCommand]
        public async Task GetLensManufacturers()
        {
            LensManufacturers.Clear();

            try
            {
                await _lensManufacturerService.InitializeAsync();
                var lensManufacturers = await _lensManufacturerService.GetLensManufacturersAsync();

                if (lensManufacturers.Any())
                {
                    foreach (var lensManufacturer in lensManufacturers)
                    {
                        LensManufacturers.Add(lensManufacturer);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task CreateLensManufacturer()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    LensManufacturer lensManufacturer = new()
                    {
                        Name = Name
                    };

                    await _lensManufacturerService.InitializeAsync();
                    await _lensManufacturerService.CreateLensManufacturerAsync(lensManufacturer);
                    await _emptyAllValues();
                    await _lensManufacturerService.GetLensManufacturersAsync();

                    Name = string.Empty;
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
        private async Task UpdateLensManufacturer(LensManufacturer lensManufacturer) =>
       await Shell.Current.GoToAsync("updateLensManufacturerView", animate: true, new Dictionary<string, object>
        {
            {"LensManufacturerObject", lensManufacturer }
        });

        [RelayCommand]
        private async Task DeleteLensManufacturer(LensManufacturer lensManufacturer)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão da marca : \n\n \"{lensManufacturer.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    await _lensManufacturerService.InitializeAsync();
                    await _lensManufacturerService.DeleteLensManufacturerAsync(lensManufacturer);
                    await GetLensManufacturers();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }

        [RelayCommand]
        private async Task GetLensManufacturerListForPicker()
        {
            try
            {
                LensManufacturerService lensManufacturerService = new LensManufacturerService();
                var LensesManufacturerList = await lensManufacturerService.GetLensManufacturersAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        public async Task<IEnumerable<LensManufacturer>> GetLensManufacturersForLensCrud()
        {
            IEnumerable<LensManufacturer> lensManufacturers = new List<LensManufacturer>();

            try
            {
                await _lensManufacturerService.InitializeAsync();
                lensManufacturers = await _lensManufacturerService.GetLensManufacturersAsync();

                return lensManufacturers;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
                await Shell.Current.GoToAsync("..", animate: true);
                return lensManufacturers;
            }
        }

        private async Task _emptyAllValues()
        {
            Name = string.Empty;
        }
    }
}
