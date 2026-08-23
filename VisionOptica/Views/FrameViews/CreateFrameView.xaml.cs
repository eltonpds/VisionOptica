using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.ViewModel.FrameViewModels;

namespace VisionOptica.Views.FrameViews;

public partial class CreateFrameView : ContentPage
{
    private readonly IFrameService _frameService;
    private readonly IFrameManufacturerService _frameManufacturerService;

    private FrameManufacturer _selectedFrameManufacturer;
    public ObservableCollection<FrameManufacturer> FrameManufacturerList = new ObservableCollection<FrameManufacturer>();

    public FrameManufacturer SelectedFrameManufacturer
    {
        get => _selectedFrameManufacturer;
        set
        {
            if (_selectedFrameManufacturer != value)
            {
                _selectedFrameManufacturer = value;
                OnPropertyChanged();
            }
        }
    }

    public CreateFrameView(FrameViewModel frameViewModel, IFrameManufacturerService frameManufacturerService, IFrameService frameService)
    {
        InitializeComponent();

        BindingContext = frameViewModel;
        _frameService = frameService;
        _frameManufacturerService = frameManufacturerService;
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        FrameManufacturer frameManufacturer = e.CurrentSelection.FirstOrDefault() as FrameManufacturer;
        List<FrameManufacturer> frameManufacturerList = new();

        if (frameManufacturer is not null)
            frameManufacturerList.Add(frameManufacturer);

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}