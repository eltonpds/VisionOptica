using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VisionOptica.Model;
using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;

namespace VisionOptica.ViewModel.FrameManufacturerViewModels
{
    [QueryProperty(nameof(FrameManufacturer), "FrameManufacturerObject")]
    public partial class UpdateFrameManufacturerViewModel : ObservableObject
    {
        private readonly IFrameManufacturerService _frameManufacturerService;

        [ObservableProperty]
        private FrameManufacturer _frameManufacturer;

        public UpdateFrameManufacturerViewModel(IFrameManufacturerService frameManufacturerService)
        {
            _frameManufacturerService = frameManufacturerService;
        }

        [RelayCommand]
        private async Task UpdateFrameManufacturer()
        {
            if (!string.IsNullOrEmpty(FrameManufacturer.Name))
            {
                await _frameManufacturerService.InitializeAsync();
                await _frameManufacturerService.UpdateFrameManufacturerAsync(_frameManufacturer);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
            }
        }
    }
}
