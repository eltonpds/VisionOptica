using VisionOptica.Model;
using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.ViewModel;
using VisionOptica.ViewModel.FrameManufacturerViewModels;

namespace VisionOptica.Views.FrameManufacturerViews;

public partial class ReadFrameManufacturerView : ContentPage
{
    private readonly IFrameManufacturerService _frameManufacturerService;

    public ReadFrameManufacturerView(FrameManufacturerViewModel frameManufacturerViewModel, IFrameManufacturerService frameManufacturerService)
    {
        BindingContext = frameManufacturerViewModel;

        InitializeComponent();

        _frameManufacturerService = frameManufacturerService;
        DropdownBorder.IsVisible = false;
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var frameManufacturers = await _frameManufacturerService.GetFrameManufacturerByNameAsync(filteredText);
        FrameManufacturersList.ItemsSource = frameManufacturers;

        if (frameManufacturers.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            FrameManufacturersList.IsVisible = false;
            FrameManufacturerGrid.ItemsSource = frameManufacturers;
        }
        else
        {
            var result = frameManufacturers
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            FrameManufacturersList.ItemsSource = result;
            FrameManufacturersList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        FrameManufacturer frameManufacturer = (FrameManufacturer)e.CurrentSelection.FirstOrDefault();
        List<FrameManufacturer> frameManufacturerList = new List<FrameManufacturer>();

        if (frameManufacturer is not null)
        {
            frameManufacturerList.Add(frameManufacturer);
        }


        if (frameManufacturerList.Any() && frameManufacturerList.FirstOrDefault().Name is string selectedFrameManufacturer)
        {
            FilterSearchBar.Text = selectedFrameManufacturer;
            FrameManufacturersList.IsVisible = false;
            DropdownBorder.IsVisible = false;
            FrameManufacturerGrid.ItemsSource = frameManufacturerList;
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void NewFrameManufacturerButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createFrameManufacturerView", true);
    }
    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}