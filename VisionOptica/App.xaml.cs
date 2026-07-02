using Microsoft.Extensions.DependencyInjection;
using VisionOptica.Repository;

namespace VisionOptica
{
    public partial class App : Application
    {
        public static UserRepository UserRepo { get; private set; }

        public App(UserRepository userRepo)
        {
            InitializeComponent();

            UserAppTheme = AppTheme.Light;

            UserRepo = userRepo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}