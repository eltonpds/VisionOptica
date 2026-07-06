using VisionOptica.Views;
using VisionOptica.Views.UserViews;

namespace VisionOptica
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("crudUserView", typeof(CrudUserView));
            Routing.RegisterRoute("createUserView", typeof(CreateUserView));
            Routing.RegisterRoute("updateUserView", typeof(UpdateUserView));
        }
    }
}
