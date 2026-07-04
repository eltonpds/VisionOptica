namespace VisionOptica.Views.UserViews;

public partial class CreateUserView : ContentPage
{
	public CreateUserView()
	{
		InitializeComponent();
	}

    private async void SaveUser_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync(animated: true);
    }
}