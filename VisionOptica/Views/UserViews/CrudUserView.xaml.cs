using VisionOptica.Model;
using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;
using VisionOptica.ViewModel.ServiceOrderViewModels;

namespace VisionOptica.Views.UserViews;

public partial class CrudUserView : ContentPage
{
    private readonly IUserService _userService;

    public CrudUserView(UserViewModel userViewModel, IUserService userService)
	{
        BindingContext = userViewModel;
		InitializeComponent();

        _userService = userService;
        DropdownBorder.IsVisible = false;
    }

    private async void NewUserButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createUserView", true);
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var users = await _userService.GetUserByNameAsync(filteredText);
        UsersList.ItemsSource = users;

        if (users.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            UsersList.IsVisible = false;
            UserGrid.ItemsSource = users;
        }
        else
        {
            var result = users
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            UsersList.ItemsSource = result;
            UsersList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        User user = (User)e.CurrentSelection.FirstOrDefault();
        List<User> userList = new List<User>();

        if(user is not null)
        {
            userList.Add(user);
        }


        if (userList.Any() && userList.FirstOrDefault().Name is string selectedUser) 
        {
            FilterSearchBar.Text = selectedUser; 
            UsersList.IsVisible = false;       
            DropdownBorder.IsVisible = false;
            UserGrid.ItemsSource = userList;
        }

        ((CollectionView)sender).SelectedItem = null; 
    }

    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        if (BindingContext is UserViewModel viewModel)
        {
            await Shell.Current.GoToAsync("//home", animate: true);
        }
    }
}