using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.ViewModel.FrameManufacturerViewModels;

namespace VisionOptica.Views.FrameManufacturerViews;

public partial class UpdateFrameManufacturerView : ContentPage
{
    private readonly IFrameManufacturerService _frameManufacturerService;

    public UpdateFrameManufacturerView(UpdateFrameManufacturerViewModel updateFrameManufacturerViewModel, IFrameManufacturerService frameManufacturerService)
    {
        InitializeComponent();

        BindingContext = updateFrameManufacturerViewModel;
        _frameManufacturerService = frameManufacturerService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}