
using IMJF.CannonFodder.MAUI.Models.Dtos;
using IMJF.CannonFodder.MAUI.Services;

namespace IMJF.CannonFodder.MAUI
{
    public partial class MainPage : ContentPage
    {
        private readonly UserApiService userApiService;

        public MainPage()
        {
            InitializeComponent();
            userApiService = new UserApiService();
        }

        private async void LoginButton_Clicked(object sender, EventArgs e)
        {
            // Get the username and password from the page
            string username = UsernameEntry.Text?.Trim();
            string password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Enter your username and password.", "OK");
                return;
            }

            try
            {
                LoginRequest request = new LoginRequest
                {
                    Username = username,
                    Password = password
                };

                var user = await userApiService.LoginAsync(request);

                if (user == null)
                {
                    await DisplayAlert("Login Failed", "Unable to log in.", "OK");
                    return;
                }

                // Keep the logged-in user's information available
                Preferences.Set("UserId", user.Id.ToString());
                Preferences.Set("Username", user.Username);
                Preferences.Set("Token", user.Token);

                await Navigation.PushAsync(new GameModePage());
            }
            catch (HttpRequestException)
            {
                await DisplayAlert("Login Failed",
                    "Unable to connect to the server. Check that the API is running.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Login Failed", ex.Message, "OK");
            }
        }

        private async void CreateAccountButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreateUserPage());
        }
    }
}
