using VisionOptica.Model;
using VisionOptica.Services.FrameServices;
using VisionOptica.ViewModel.FrameViewModels;

namespace VisionOptica.Views.FrameViews;

public partial class ReadFrameView : ContentPage
{
    private readonly IFrameService _frameService;

    public ReadFrameView(FrameViewModel frameViewModel, IFrameService frameService)
    {
        InitializeComponent();

        BindingContext = frameViewModel;
        _frameService = frameService;

        DropdownBorder.IsVisible = false;
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var framees = await _frameService.GetFrameByNameAsync(filteredText);
        FramesList.ItemsSource = framees;

        if (framees.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            FramesList.IsVisible = false;
            FrameGrid.ItemsSource = framees;
        }
        else
        {
            var result = framees
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            FramesList.ItemsSource = result;
            FramesList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        VisionOptica.Model.Frame frame = (VisionOptica.Model.Frame)e.CurrentSelection.FirstOrDefault();
        List<VisionOptica.Model.Frame> frameList = new List<VisionOptica.Model.Frame>();

        if (frame is not null)
        {
            frameList.Add(frame);
        }


        if (frameList.Any() && frameList.FirstOrDefault().Name is string selectedFrame)
        {
            FilterSearchBar.Text = selectedFrame;
            FramesList.IsVisible = false;
            DropdownBorder.IsVisible = false;
            FrameGrid.ItemsSource = frameList;
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void NewFrameButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createFrameView", true);
    }
    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}