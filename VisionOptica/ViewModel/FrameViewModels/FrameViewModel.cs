using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;

namespace VisionOptica.ViewModel.FrameViewModels
{
    public partial class FrameViewModel : ObservableObject
    {
        private readonly IFrameService _frameService;
        private readonly IFrameManufacturerService _frameManufacturerService;
        private FrameManufacturer _selectedFrameManufacturer;

        public ObservableCollection<VisionOptica.Model.Frame> FramesList { get; set; } = new();
        public ObservableCollection<FrameManufacturer> FrameManufacturerList { get; set; } = new();

        [ObservableProperty]
        private string _code;
        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private double _price;
        [ObservableProperty]
        private bool _sunFrame;
        [ObservableProperty]
        private bool _polarized;
        [ObservableProperty]
        private string _manufacturerName;

        [ObservableProperty]
        private string _priceNewCulture;

        public FrameManufacturer SelectedFrameManufacturer
        {
            get => _selectedFrameManufacturer;
            set { _selectedFrameManufacturer = value; OnPropertyChanged(); }
        }

        public FrameViewModel(IFrameService frameService, IFrameManufacturerService frameManufacturerService)
        {
            _frameService = frameService;
            _frameManufacturerService = frameManufacturerService;
        }

        [RelayCommand]
        public async Task GetFrames()
        {
            FramesList.Clear();

            try
            {
                await _frameService.InitializeAsync();
                var frames = await _frameService.GetFramesAsync();

                if (frames.Any())
                {
                    foreach (var frame in frames)
                    {
                        OrganizeInformationsForDisplay(frame);
                        FramesList.Add(frame);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public async Task GetFrameManufacturersToCreateNewFrame()
        {
            FrameManufacturerList.Clear();

            try
            {
                await _frameManufacturerService.InitializeAsync();
                var frameManufacturers = await _frameManufacturerService.GetFrameManufacturersAsync();

                if (frameManufacturers.Any())
                {
                    foreach (var frameManufacturer in frameManufacturers)
                    {
                        FrameManufacturerList.Add(frameManufacturer);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task CreateFrame()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    VisionOptica.Model.Frame frame = new()
                    {
                        Code = Code,
                        Name = Name,
                        Price = Price,
                        SunFrame = SunFrame,
                        Polarized = Polarized,
                        ManufacturerName = SelectedFrameManufacturer.Name
                    };

                    await _frameService.InitializeAsync();
                    await _frameService.CreateFrameAsync(frame);

                    await _emptyAllValues();

                    await _frameService.GetFramesAsync();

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

        [RelayCommand]
        private async Task UpdateFrame(VisionOptica.Model.Frame frame) =>
       await Shell.Current.GoToAsync("updateFrameView", animate: true, new Dictionary<string, object>
        {
            {"FrameObject", frame }
        });

        [RelayCommand]
        private async Task DeleteFrame(VisionOptica.Model.Frame frame)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão da marca : \n\n \"{frame.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    await _frameService.InitializeAsync();
                    await _frameService.DeleteFrameAsync(frame);
                    await GetFrames();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }

        private void OrganizeInformationsForDisplay(VisionOptica.Model.Frame frame)
        {
            frame.PriceNewCurrent = $"R$ {ExtensionMethods.TransformNumbersCulture(frame.Price)}";
        }

        private async Task _emptyAllValues()
        {
            Code = string.Empty;
            Name = string.Empty;
            Price = 0;
            SunFrame = false;
            Polarized = false;
            ManufacturerName = string.Empty;
        }
    }
}
