namespace VisionOptica.Views;

public partial class CrudClientsView : ContentPage
{
	public CrudClientsView()
	{
		InitializeComponent();

		var clientList = new List<string>();
		clientList.Add("Elton");
		clientList.Add("Débora");
		clientList.Add("Xuliana");
		clientList.Add("Drielle");

		Picker clientPicker = new Picker { Title = "Selecione um Cliente"};
        clientPicker.ItemsSource = clientList;
	}

    private void BackButton_Clicked(object sender, EventArgs e)
    {

    }

    private void SaveButton_Clicked(object sender, EventArgs e)
    {

    }
}