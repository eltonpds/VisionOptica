namespace VisionOptica.Views;

public partial class HomeView : ContentPage
{
	public HomeView()
	{
		InitializeComponent();

        btnServiceOrderView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//serviceOrderView", animate: true);
        btnCreateServiceOrderView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//createServiceOrderView", animate: true);
        btnReports.Clicked += async (s, e) => await Shell.Current.GoToAsync("//reportsView", animate: true);
        btnCrudUser.Clicked += async (s, e) => await Shell.Current.GoToAsync("//crudUserView", animate: true);
		btnDoctorView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//readDoctorView", animate: true);
        btnClientView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//readClientView", animate: true);
        btnLensView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//readLensView", animate: true);
        btnLensManufacturerView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//readLensManufacturerView", animate: true);
        btnFrameManufacturerView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//readFrameManufacturerView", animate: true);
        btnFrameView.Clicked += async (s, e) => await Shell.Current.GoToAsync("//readFrameView", animate: true);
    }
}