using VisionOptica.Services.LensServices;
using VisionOptica.ViewModel.LensManufacturerViewModels;

namespace VisionOptica.Views.LensManufacturerViews;

public partial class UpdateLensManufacturerView : ContentPage
{
    private readonly ILensManufacturerService _lensManufacturerService;

    public UpdateLensManufacturerView(UpdateLensManufacturerViewModel updateLensManufacturerViewModel, ILensManufacturerService lensManufacturerService)
    {
        InitializeComponent();

        BindingContext = updateLensManufacturerViewModel;
        _lensManufacturerService = lensManufacturerService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}