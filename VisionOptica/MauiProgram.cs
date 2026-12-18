using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using QuestPDF.Infrastructure;
using VisionOptica.Services.ClientServices;
using VisionOptica.Services.DoctorServices;
using VisionOptica.Services.FrameManufacturerServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.Services.LensManufacturerServices;
using VisionOptica.Services.LensServices;
using VisionOptica.Services.LoginServices;
using VisionOptica.Services.PaymentOptionsServices;
using VisionOptica.Services.ServiceOrderItemsServices;
using VisionOptica.Services.ServiceOrderServices;
using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;
using VisionOptica.ViewModel.ClientViewModels;
using VisionOptica.ViewModel.DoctorViewModel;
using VisionOptica.ViewModel.FrameManufacturerViewModels;
using VisionOptica.ViewModel.FrameViewModels;
using VisionOptica.ViewModel.LensManufacturerViewModels;
using VisionOptica.ViewModel.LensViewModels;
using VisionOptica.ViewModel.ServiceOrderViewModels;
using VisionOptica.Views;
using VisionOptica.Views.ClientViews;
using VisionOptica.Views.DoctorViews;
using VisionOptica.Views.FrameManufacturerViews;
using VisionOptica.Views.FrameViews;
using VisionOptica.Views.LensManufacturerViews;
using VisionOptica.Views.LensViews;
using VisionOptica.Views.LoginViews;
using VisionOptica.Views.ServiceOrderViews;
using VisionOptica.Views.UserViews;

namespace VisionOptica
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var builder = MauiApp.CreateBuilder();

            builder.Services.AddSingleton<ILoginService, LoginService>();
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<IDoctorService, DoctorService>();
            builder.Services.AddSingleton<IClientService, ClientService>();
            builder.Services.AddSingleton<IFrameManufacturerService, FrameManufacturerService>();
            builder.Services.AddSingleton<IFrameService, FrameService>();
            builder.Services.AddSingleton<ILensManufacturerService, LensManufacturerService>();
            builder.Services.AddSingleton<ILensService, LensService>();
            builder.Services.AddSingleton<IServiceOrderService, ServiceOrderService>();
            builder.Services.AddSingleton<IServiceOrderItemsService, ServiceOrderItemsService>();
            builder.Services.AddSingleton<IPaymentOptionsService, PaymentOptionsService>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<UserViewModel>();     
            builder.Services.AddTransient<DoctorViewModel>();
            builder.Services.AddTransient<ClientViewModel>();
            builder.Services.AddTransient<LensViewModel>();
            builder.Services.AddTransient<LensManufacturerViewModel>();
            builder.Services.AddTransient<FrameManufacturerViewModel>();
            builder.Services.AddTransient<FrameViewModel>();
            builder.Services.AddTransient<ServiceOrderViewModel>();
            builder.Services.AddTransient<ReportViewModel>();

            builder.Services.AddTransient<UpdateUserViewModel>();
            builder.Services.AddTransient<UpdateDoctorViewModel>();
            builder.Services.AddTransient<UpdateClientViewModel>();
            builder.Services.AddTransient<UpdateFrameManufacturerViewModel>();
            builder.Services.AddTransient<UpdateLensManufacturerViewModel>();
            builder.Services.AddTransient<UpdateLensViewModel>();
            builder.Services.AddSingleton<UpdateFrameViewModel>();
            builder.Services.AddSingleton<SummaryViewModel>();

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

            builder.Services.AddTransient<ReadLensManufacturerView>();
            builder.Services.AddTransient<CreateLensManufacturerView>();
            builder.Services.AddTransient<UpdateLensManufacturerView>();

            builder.Services.AddTransient<ReadLensView>();
            builder.Services.AddTransient<CreateLensView>();
            builder.Services.AddTransient<UpdateLensView>();

            builder.Services.AddTransient<ReadFrameManufacturerView>();
            builder.Services.AddTransient<CreateFrameManufacturerView>();
            builder.Services.AddTransient<UpdateFrameManufacturerView>();

            builder.Services.AddTransient<ReadFrameView>();
            builder.Services.AddTransient<CreateFrameView>();
            builder.Services.AddTransient<UpdateFrameView>();

            builder.Services.AddTransient<ServiceOrderView>();
            builder.Services.AddTransient<CreateServiceOrderView>();

            builder.Services.AddTransient<ReportView>();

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
