using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.ViewModel.FrameManufacturerViewModels;

namespace VisionOptica.Views.FrameManufacturerViews;

public partial class CreateFrameManufacturerView : ContentPage
{
    private readonly IFrameManufacturerService _frameManufacturerService;

    public CreateFrameManufacturerView(FrameManufacturerViewModel frameManufacturerViewModel, IFrameManufacturerService frameManufacturerService)
    {
        BindingContext = frameManufacturerViewModel;

        InitializeComponent();

        _frameManufacturerService = frameManufacturerService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}