using VisionOptica.Model;
using VisionOptica.Services.LoginServices;
using VisionOptica.Views;
using VisionOptica.Views.LoginViews;
using VisionOptica.Views.ClientViews;
using VisionOptica.Views.DoctorViews;
using VisionOptica.Views.FrameManufacturerViews;
using VisionOptica.Views.FrameViews;
using VisionOptica.Views.LensManufacturerViews;
using VisionOptica.Views.LensViews;
using VisionOptica.Views.ServiceOrderViews;
using VisionOptica.Views.UserViews;

namespace VisionOptica
{
    public partial class AppShell : Shell
    {
        private readonly ILoginService _loginService;

        public AppShell(ILoginService loginService)
        {
            InitializeComponent();

            _loginService = loginService;

            Routing.RegisterRoute("loading", typeof(LoadingView));

            Routing.RegisterRoute("home", typeof(HomeView));

            Routing.RegisterRoute("createUserView", typeof(CreateUserView));
            Routing.RegisterRoute("updateUserView", typeof(UpdateUserView));

            Routing.RegisterRoute("createDoctorView", typeof(CreateDoctorView));
            Routing.RegisterRoute("updateDoctorView", typeof(UpdateDoctorView));

            Routing.RegisterRoute("createClientView", typeof(CreateClientView));
            Routing.RegisterRoute("updateClientView", typeof(UpdateClientView));

            Routing.RegisterRoute("createFrameManufacturerView", typeof(CreateFrameManufacturerView));
            Routing.RegisterRoute("updateFrameManufacturerView", typeof(UpdateFrameManufacturerView));

            Routing.RegisterRoute("createFrameView", typeof(CreateFrameView));
            Routing.RegisterRoute("updateFrameView", typeof(UpdateFrameView));

            Routing.RegisterRoute("createLensManufacturerView", typeof(CreateLensManufacturerView));
            Routing.RegisterRoute("updateLensManufacturerView", typeof(UpdateLensManufacturerView));

            Routing.RegisterRoute("createLensView", typeof(CreateLensView));
            Routing.RegisterRoute("updateLensView", typeof(UpdateLensView));

            Routing.RegisterRoute("createServiceOrderView", typeof(CreateServiceOrderView));
            Routing.RegisterRoute("summaryView", typeof(SummaryView));

            Routing.RegisterRoute("reportsView", typeof(ReportView));
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirme = await DisplayAlertAsync("SAIR", "Deseja realmente sair?", "Sim", "Não");

            if (confirme)
            {
                await _loginService.LogoutAsync();
            }
        }
    }
}
