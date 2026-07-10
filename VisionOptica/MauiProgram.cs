using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using VisionOptica.Services.ClientServices;
using VisionOptica.Services.DoctorServices;
using VisionOptica.Services.LoginServices;
using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;
using VisionOptica.ViewModel.ClientViewModels;
using VisionOptica.ViewModel.DoctorViewModel;
using VisionOptica.Views;
using VisionOptica.Views.ClientViews;
using VisionOptica.Views.DoctorViews;
using VisionOptica.Views.UserViews;

namespace VisionOptica
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddSingleton<UserViewModel>();     
            builder.Services.AddSingleton<DoctorViewModel>();
            builder.Services.AddSingleton<ClientViewModel>();

            builder.Services.AddTransient<UpdateUserViewModel>();
            builder.Services.AddTransient<UpdateDoctorViewModel>();
            builder.Services.AddTransient<UpdateClientViewModel>();

            builder.Services.AddTransient<LoadingView>();
            builder.Services.AddTransient<LoginView>();
            builder.Services.AddTransient<CrudUserView>();
            builder.Services.AddTransient<CreateUserView>();
            builder.Services.AddTransient<UpdateUserView>();
            builder.Services.AddTransient<ReadDoctorView>();
            builder.Services.AddTransient<CreateDoctorView>();
            builder.Services.AddTransient<UpdateDoctorView>();
            builder.Services.AddTransient<ReadClientView>();
            builder.Services.AddTransient<CreateClientView>();
            builder.Services.AddTransient<UpdateClientView>();

            builder.Services.AddSingleton<ILoginService, LoginService>();
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<IDoctorService, DoctorService>();
            builder.Services.AddSingleton<IClientService, ClientService>();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            
            return builder.Build();
        }
    }
}
