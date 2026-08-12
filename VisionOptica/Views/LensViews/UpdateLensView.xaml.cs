using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.LensManufacturerServices;
using VisionOptica.Services.LensServices;
using VisionOptica.ViewModel.LensViewModels;

namespace VisionOptica.Views.LensViews;

public partial class UpdateLensView : ContentPage
{
    private readonly ILensService _lensService;
    private readonly ILensManufacturerService _lensManufacturerService;

    private LensManufacturer _selectedLensManufacturer;
    public ObservableCollection<LensManufacturer> LensManufacturerList = new ObservableCollection<LensManufacturer>();

    public LensManufacturer SelectedLensManufacturer
    {
        get => _selectedLensManufacturer;
        set
        {
            if (_selectedLensManufacturer != value)
            {
                _selectedLensManufacturer = value;
                OnPropertyChanged();
            }
        }
    }

    public UpdateLensView(UpdateLensViewModel updateLensViewModel, ILensService lensService, ILensManufacturerService lensManufacturerService)
    {
        InitializeComponent();

        BindingContext = updateLensViewModel;
        _lensService = lensService;
        _lensManufacturerService = lensManufacturerService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}