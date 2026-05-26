namespace VisionOptica.Views;

public partial class HomeView : ContentPage
{
	public HomeView()
	{
		InitializeComponent();

        btnServiceOrder.Clicked += async (s, e) => await Shell.Current.GoToAsync("homeView?viewName=serviceOrder");
        btnCrudFrame.Clicked += async (s, e) => await Shell.Current.GoToAsync("homeView?viewName=crudFrame");
    }
}