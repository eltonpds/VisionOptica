using VisionOptica.Model;
using VisionOptica.Services.DoctorServices;
using VisionOptica.ViewModel;
using VisionOptica.ViewModel.DoctorViewModel;

namespace VisionOptica.Views.DoctorViews;

public partial class ReadDoctorView : ContentPage
{
    private readonly IDoctorService _doctorService;

	public ReadDoctorView(DoctorViewModel doctorViewModel, IDoctorService doctorService)
	{
        BindingContext = doctorViewModel;

		InitializeComponent();

        _doctorService = doctorService;
        DropdownBorder.IsVisible = false;
    }

	private async void NewDoctorButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createDoctorView", true);
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var doctors = await _doctorService.GetDoctorByNameAsync(filteredText);
        DoctorsList.ItemsSource = doctors;

        if (doctors.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            DoctorsList.IsVisible = false;
            DoctorGrid.ItemsSource = doctors;
        }
        else
        {
            var result = doctors
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            DoctorsList.ItemsSource = result;
            DoctorsList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Doctor doctor = (Doctor)e.CurrentSelection.FirstOrDefault();
        List<Doctor> doctorList = new List<Doctor>();

        if (doctor is not null)
        {
            doctorList.Add(doctor);
        }


        if (doctorList.Any() && doctorList.FirstOrDefault().Name is string selectedDoctor)
        {
            FilterSearchBar.Text = selectedDoctor;
            DoctorsList.IsVisible = false;
            DropdownBorder.IsVisible = false;

            doctorList = ExtensionMethods.ReduceEveryNameToTwoWords(doctorList);
            DoctorGrid.ItemsSource = doctorList;
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}