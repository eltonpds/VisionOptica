using VisionOptica.Model;
using VisionOptica.Views;
using VisionOptica.Views.UserViews;

namespace VisionOptica
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("loading", typeof(LoadingView));
            Routing.RegisterRoute("login", typeof(LoginView));
            Routing.RegisterRoute("crudUserView", typeof(CrudUserView));
            Routing.RegisterRoute("createUserView", typeof(CreateUserView));
            Routing.RegisterRoute("updateUserView", typeof(UpdateUserView));

            User userSession = ExtensionMethods.GetUserSession();
            HelloLoggedUser.Text = $"Olá, {userSession.Name}";
        }
    }
}
