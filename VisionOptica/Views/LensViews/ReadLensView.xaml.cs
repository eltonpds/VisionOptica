using VisionOptica.Model;
using VisionOptica.Services.LensServices;
using VisionOptica.ViewModel.LensViewModels;

namespace VisionOptica.Views.LensViews;

public partial class ReadLensView : ContentPage
{
    private readonly ILensService _lensService;

    public ReadLensView(LensViewModel lensViewModel, ILensService lensService)
    {
        InitializeComponent();

        BindingContext = lensViewModel;
        _lensService = lensService;

        DropdownBorder.IsVisible = false;
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var lenses = await _lensService.GetLensByNameAsync(filteredText);
        LensesList.ItemsSource = lenses;

        if (lenses.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            LensesList.IsVisible = false;
            LensGrid.ItemsSource = lenses;
        }
        else
        {
            var result = lenses
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            LensesList.ItemsSource = result;
            LensesList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Lens lens = (Lens)e.CurrentSelection.FirstOrDefault();
        List<Lens> lensList = new List<Lens>();

        if (lens is not null)
        {
            lensList.Add(lens);
        }


        if (lensList.Any() && lensList.FirstOrDefault().Name is string selectedLens)
        {
            FilterSearchBar.Text = selectedLens;
            LensesList.IsVisible = false;
            DropdownBorder.IsVisible = false;
            LensGrid.ItemsSource = lensList;
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void NewLensButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createLensView", true);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}