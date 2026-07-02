using VisionOptica.Views;

namespace VisionOptica
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("home", typeof(HomeView));

            Routing.RegisterRoute("crudUserView", typeof(CrudUserView));
        }
    }
}
