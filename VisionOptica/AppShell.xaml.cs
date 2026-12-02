using VisionOptica.Model;
using VisionOptica.Views;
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
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("home", typeof(HomeView));

            Routing.RegisterRoute("loading", typeof(LoadingView));
            Routing.RegisterRoute("login", typeof(LoginView));

            Routing.RegisterRoute("crudUserView", typeof(CrudUserView));
            Routing.RegisterRoute("createUserView", typeof(CreateUserView));
            Routing.RegisterRoute("updateUserView", typeof(UpdateUserView));

            Routing.RegisterRoute("readDoctorView", typeof(ReadDoctorView));
            Routing.RegisterRoute("createDoctorView", typeof(CreateDoctorView));
            Routing.RegisterRoute("updateDoctorView", typeof(UpdateDoctorView));

            Routing.RegisterRoute("readClientView", typeof(ReadClientView));
            Routing.RegisterRoute("createClientView", typeof(CreateClientView));
            Routing.RegisterRoute("updateClientView", typeof(UpdateClientView));

            Routing.RegisterRoute("readFrameManufacturerView", typeof(ReadFrameManufacturerView));
            Routing.RegisterRoute("createFrameManufacturerView", typeof(CreateFrameManufacturerView));
            Routing.RegisterRoute("updateFrameManufacturerView", typeof(UpdateFrameManufacturerView));

            Routing.RegisterRoute("readFrameView", typeof(ReadFrameView));
            Routing.RegisterRoute("createFrameView", typeof(CreateFrameView));
            Routing.RegisterRoute("updateFrameView", typeof(UpdateFrameView));

            Routing.RegisterRoute("readLensManufacturerView", typeof(ReadLensManufacturerView));
            Routing.RegisterRoute("createLensManufacturerView", typeof(CreateLensManufacturerView));
            Routing.RegisterRoute("updateLensManufacturerView", typeof(UpdateLensManufacturerView));

            Routing.RegisterRoute("readLensView", typeof(ReadLensView));
            Routing.RegisterRoute("createLensView", typeof(CreateLensView));
            Routing.RegisterRoute("updateLensView", typeof(UpdateLensView));

            Routing.RegisterRoute("serviceOrderView", typeof(ServiceOrderView));
            Routing.RegisterRoute("summaryView", typeof(SummaryView));

            //User userSession = ExtensionMethods.GetUserSession();
            //HelloLoggedUser.Text = $"Olá, {userSession.Name}";
        }
    }
}
