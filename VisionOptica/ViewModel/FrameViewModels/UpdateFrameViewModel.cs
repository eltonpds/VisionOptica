using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using VisionOptica.Model;
using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;

namespace VisionOptica.ViewModel.FrameViewModels
{
    [QueryProperty(nameof(VisionOptica.Model.Frame), "FrameObject")]
    public partial class UpdateFrameViewModel : ObservableObject, INotifyPropertyChanged
    {
        private readonly IFrameService _frameService;
        private readonly IFrameManufacturerService _frameManufacturerService;
        private FrameManufacturer _selectedFrameManufacturer { get; set; } = new();

        [ObservableProperty]
        private VisionOptica.Model.Frame _frame;

        public ObservableCollection<FrameManufacturer> FrameManufacturerList { get; set; } = new();

        public FrameManufacturer SelectedFrameManufacturer
        {
            get => _selectedFrameManufacturer;
            set
            {
                if (_selectedFrameManufacturer != value)
                {
                    _selectedFrameManufacturer = value;
                    OnPropertyChanged();
                }
            }
        }

        public UpdateFrameViewModel(IFrameService frameService, IFrameManufacturerService frameManufacturerService)
        {
            _frameService = frameService;
            _frameManufacturerService = frameManufacturerService;
        }

        [RelayCommand]
        private async Task UpdateFrame()
        {
            if (!string.IsNullOrEmpty(_frame.Name))
            {
                if (_frame.ManufacturerName.Equals(SelectedFrameManufacturer.Name) is false)
                    _frame.ManufacturerName = SelectedFrameManufacturer.Name;

                await _frameService.InitializeAsync();
                await _frameService.UpdateFrameAsync(_frame);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
            }
        }

        [RelayCommand]
        public async Task GetFrameManufacturersForUpdateFrame()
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

                if (FrameManufacturerList.Any())
                    SelectedFrameManufacturer = FrameManufacturerList.Where(x => x.Name.Equals(_frame.ManufacturerName)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }
    }
}
