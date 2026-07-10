using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.ViewModel.FrameManufacturerViewModels;

namespace VisionOptica.Views.FrameManufacturerViews;

public partial class CreateFrameManufacturerView : ContentPage
{
    private readonly IFrameManufacturerService _frameManufacturerService;

    public CreateFrameManufacturerView(FrameManufacturerViewModel frameManufacturerViewModel1, IFrameManufacturerService frameManufacturerService1)
    {
        InitializeComponent();

        BindingContext = frameManufacturerViewModel1;
        _frameManufacturerService = frameManufacturerService1;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}