namespace VisionOptica.Views;

public partial class CrudDoctorView : ContentPage
{
	public CrudDoctorView()
	{
		InitializeComponent(); 
        
        var doctorList = new List<string>();
        doctorList.Add("Elton");
        doctorList.Add("Débora");
        doctorList.Add("Xuliana");
        doctorList.Add("Drielle");

        Picker clientPicker = new Picker { Title = "Selecione um Médico" };
        clientPicker.ItemsSource = doctorList;

        var ufList = new List<string>();
        doctorList.Add("PE");
        doctorList.Add("AL");
        doctorList.Add("PB");

        Picker ufPicker = new Picker { Title = "UF" };
        ufPicker.ItemsSource = ufList;
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {

    }

    private void SaveButton_Clicked(object sender, EventArgs e)
    {

    }
}