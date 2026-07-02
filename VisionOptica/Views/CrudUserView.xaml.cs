using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Repository;

namespace VisionOptica.Views;

[QueryProperty(nameof(View), "crudUsers")]
public partial class CrudUserView : ContentPage
{
    UserRepository repository;
    public ObservableCollection<User> Users { get; set; }

    public CrudUserView(UserRepository userRepository)
	{
		InitializeComponent();
        repository = userRepository;

        Users = new ObservableCollection<User>
        {
            new User { Id = 0, Name = "Débora", Username = "debby", Password="123", ProfileString = ProfileEnum.Admin.DisplayName() },
            new User { Id = 1, Name = "Mãe de Débora", Username = "mamusca", Password="456", ProfileString = ProfileEnum.Common.DisplayName() },
            new User { Id = 2, Name = "Programador mais lindo do mundo", Username = "programadorlindo", Password="789", ProfileString = ProfileEnum.Common.DisplayName() }
        };

        BindingContext = this;
    }

    public void LoadUsers()
    {
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {

    }

    private void SaveButton_Clicked(object sender, EventArgs e)
    {
        //if (user is not null)
        //{
        //    await repository.SaveUserAsync(user);
        //    await Shell.Current.GoToAsync("..");
        //}
    }
}