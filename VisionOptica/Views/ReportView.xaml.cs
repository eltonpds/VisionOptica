using VisionOptica.Model;
using VisionOptica.ViewModel;

namespace VisionOptica.Views;

public partial class ReportView : ContentPage
{
    public ReportView(ReportViewModel reportViewModel)
    {
        InitializeComponent();

        BindingContext = reportViewModel;

        YearList.SelectedIndex = 0;
        MonthList.SelectedIndex = 0;
    }

    private async void GoBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///home", true);
    }
}