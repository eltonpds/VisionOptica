namespace VisionOptica.Views;

public partial class LoadingView : ContentPage
{
	public LoadingView()
	{
		InitializeComponent();
	}

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        await Shell.Current.GoToAsync("login");

        base.OnNavigatedTo(args);
    }
}