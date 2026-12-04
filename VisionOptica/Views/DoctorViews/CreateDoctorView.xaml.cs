using VisionOptica.Services.DoctorServices;
using VisionOptica.ViewModel.DoctorViewModel;

namespace VisionOptica.Views.DoctorViews;

public partial class CreateDoctorView : ContentPage
{
	private readonly IDoctorService _doctorService;

    public CreateDoctorView(DoctorViewModel doctorViewModel, IDoctorService doctorService)
	{
		BindingContext = doctorViewModel;

		InitializeComponent();

		_doctorService = doctorService;
	}

	private async void GoBack_Clicked(object sender, EventArgs e)
	{
        await Shell.Current.GoToAsync("..", true);
    }
}