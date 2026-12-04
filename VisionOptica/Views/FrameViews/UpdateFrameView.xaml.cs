using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.ViewModel.FrameViewModels;

namespace VisionOptica.Views.FrameViews;

public partial class UpdateFrameView : ContentPage
{
    private readonly IFrameService _frameService;
    private readonly IFrameManufacturerService _frameManufacturerService;

    public UpdateFrameView(UpdateFrameViewModel updateFrameViewModel, IFrameService frameService, IFrameManufacturerService frameManufacturerService)
    {
        InitializeComponent();

        BindingContext = updateFrameViewModel;
        _frameService = frameService;
        _frameManufacturerService = frameManufacturerService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}