using VisionOptica.Services.LensServices;
using VisionOptica.ViewModel.LensManufacturerViewModels;

namespace VisionOptica.Views.LensManufacturerViews;

public partial class CreateLensManufacturerView : ContentPage
{
    private readonly ILensManufacturerService _lensManufacturerService;

    public CreateLensManufacturerView(LensManufacturerViewModel lensManufacturerViewModel, ILensManufacturerService lensManufacturerService)
    {
        BindingContext = lensManufacturerViewModel;

        InitializeComponent();

        _lensManufacturerService = lensManufacturerService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}