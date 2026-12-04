using VisionOptica.Model;
using VisionOptica.Services.LensServices;
using VisionOptica.ViewModel.LensManufacturerViewModels;

namespace VisionOptica.Views.LensManufacturerViews;

public partial class ReadLensManufacturerView : ContentPage
{
    private readonly ILensManufacturerService _lensManufacturerService;

    public ReadLensManufacturerView(LensManufacturerViewModel lensManufacturerViewModel, ILensManufacturerService lensManufacturerService)
    {
        BindingContext = lensManufacturerViewModel;

        InitializeComponent();

        _lensManufacturerService = lensManufacturerService;
        DropdownBorder.IsVisible = false;
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var lensManufacturers = await _lensManufacturerService.GetLensManufacturerByNameAsync(filteredText);
        LensManufacturersList.ItemsSource = lensManufacturers;

        if (lensManufacturers.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            LensManufacturersList.IsVisible = false;
            LensManufacturerGrid.ItemsSource = lensManufacturers;
        }
        else
        {
            var result = lensManufacturers
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            LensManufacturersList.ItemsSource = result;
            LensManufacturersList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        LensManufacturer lensManufacturer = (LensManufacturer)e.CurrentSelection.FirstOrDefault();
        List<LensManufacturer> lensManufacturerList = new List<LensManufacturer>();

        if (lensManufacturer is not null)
        {
            lensManufacturerList.Add(lensManufacturer);
        }


        if (lensManufacturerList.Any() && lensManufacturerList.FirstOrDefault().Name is string selectedLensManufacturer)
        {
            FilterSearchBar.Text = selectedLensManufacturer;
            LensManufacturersList.IsVisible = false;
            DropdownBorder.IsVisible = false;
            LensManufacturerGrid.ItemsSource = lensManufacturerList;
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void NewLensManufacturerButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createLensManufacturerView", true);
    }
    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}