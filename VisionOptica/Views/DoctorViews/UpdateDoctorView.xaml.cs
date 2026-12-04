using CommunityToolkit.Mvvm.Input;
using VisionOptica.Model;
using VisionOptica.Services.DoctorServices;
using VisionOptica.ViewModel.DoctorViewModel;

namespace VisionOptica.Views.DoctorViews;

public partial class UpdateDoctorView : ContentPage
{
	private readonly IDoctorService _doctorService;

	public UpdateDoctorView(UpdateDoctorViewModel updateDoctorViewModel, IDoctorService doctorService)
	{
		BindingContext = updateDoctorViewModel;

		InitializeComponent();

		_doctorService = doctorService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}