using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.LensServices;
using VisionOptica.ViewModel.LensManufacturerViewModels;
using VisionOptica.ViewModel.LensViewModels;

namespace VisionOptica.Views.LensViews;

public partial class CreateLensView : ContentPage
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

    public CreateLensView(LensViewModel lensViewModel, ILensManufacturerService lensManufacturerService, ILensService lensService)
    {
        InitializeComponent();

        BindingContext = lensViewModel;
        _lensService = lensService;
        _lensManufacturerService = lensManufacturerService;

        //LensManufacturerList = GetLensManufacturersForCreateNewLensAsync();
    }

    //public Task<IEnumerable<LensManufacturer>> GetLensManufacturersForCreateNewLensAsync()
    //{
    //    List<LensManufacturer> lensManufacturers = _lensManufacturerService.GetLensManufacturersForLensAsync();

    //    foreach (var l in lensManufacturers)
    //    {
    //        l.
    //    }
        
    //    return lensManufacturers;
    //}

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        LensManufacturer lensManufacturer = (LensManufacturer)e.CurrentSelection.FirstOrDefault();
        List<LensManufacturer> lensManufacturerList = new List<LensManufacturer>();

        if (lensManufacturer is not null)
            lensManufacturerList.Add(lensManufacturer); 

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}