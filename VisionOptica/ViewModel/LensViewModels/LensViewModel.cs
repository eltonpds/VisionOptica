using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.LensServices;

namespace VisionOptica.ViewModel.LensViewModels
{
    public partial class LensViewModel : ObservableObject
    {
    #region Properties
        private readonly ILensService _lensService;
        private readonly ILensManufacturerService _lensManufacturerService;
        private LensManufacturer _selectedLensManufacturer;

        public ObservableCollection<Lens> LensesList { get; set; } = new();
        public ObservableCollection<LensManufacturer> LensManufacturerList { get; set; } = new();

        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private double _price;
        [ObservableProperty]
        private int _estimatedDeliveryDays;
        [ObservableProperty]
        private bool _itIsSolar;
        [ObservableProperty]
        private string _manufacturerName;
        [ObservableProperty]
        private string _observation;

        [ObservableProperty]
        private string _priceNewCulture;

        [ObservableProperty]
        private string _deliveryDays;

        public LensManufacturer SelectedLensManufacturer
        {
            get => _selectedLensManufacturer;
            set { _selectedLensManufacturer = value; OnPropertyChanged(); }
        }
        #endregion

        public LensViewModel(ILensService lensService, ILensManufacturerService lensManufacturerService)
        {
            _lensService = lensService;
            _lensManufacturerService = lensManufacturerService;
        }

        [RelayCommand]
        public async Task GetLenss()
        {
            LensesList.Clear();

            try
            {
                await _lensService.InitializeAsync();
                var lenss = await _lensService.GetLenssAsync();

                if (lenss.Any())
                {
                    foreach (var lens in lenss)
                    {
                        OrganizeInformationsForDisplay(lens);
                        LensesList.Add(lens);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public async Task GetLensManufacturersForCreateNewLens()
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

        [RelayCommand]
        private async Task CreateLens()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name) && !double.IsNaN(Price) && EstimatedDeliveryDays != 0 && !string.IsNullOrEmpty(SelectedLensManufacturer.Name))
                {
                    Lens lens = new()
                    {
                        Name = Name,
                        Price = Price,
                        EstimatedDeliveryDays = EstimatedDeliveryDays,
                        SunLens = (ItIsSolar ? true : false),
                        ManufacturerName = SelectedLensManufacturer.Name,
                        Observation = Observation
                    };

                    await _lensService.InitializeAsync();
                    await _lensService.CreateLensAsync(lens);
                    await _emptyAllValues();
                    await _lensService.GetLenssAsync();

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "Campos obrigatórios em branco", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async Task _emptyAllValues()
        {
            Name = string.Empty;
            Price = 0;
            EstimatedDeliveryDays = 0;
            ItIsSolar = false;
            ManufacturerName = string.Empty;
            Observation = string.Empty;
        }

        [RelayCommand]
        private async Task UpdateLens(Lens lens) =>
       await Shell.Current.GoToAsync("updateLensView", animate: true, new Dictionary<string, object>
        {
            {"LensObject", lens }
        });

        [RelayCommand]
        private async Task DeleteLens(Lens lens)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão da marca : \n\n \"{lens.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    await _lensService.InitializeAsync();
                    await _lensService.DeleteLensAsync(lens);
                    await GetLenss();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }

        private void OrganizeInformationsForDisplay(Lens lens)
        {
            lens.PriceNewCurrent = ExtensionMethods.TransformNumbersCulture(lens.Price);
            lens.DeliveryDays = $"{lens.EstimatedDeliveryDays} dia(s)";
        }
    }
}
