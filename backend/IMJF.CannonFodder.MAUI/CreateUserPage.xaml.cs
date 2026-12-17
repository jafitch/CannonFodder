
using IMJF.CannonFodder.MAUI.Models;
using IMJF.CannonFodder.MAUI.Services;

namespace IMJF.CannonFodder.MAUI;

public partial class CreateUserPage : ContentPage
{
    private readonly UserApiService userApiService;

    public CreateUserPage()
    {
        InitializeComponent();

        userApiService = new UserApiService();
    }

    private async void CreateAccountButton_Clicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text?.Trim();
        string password = PasswordEntry.Text;
        string confirmPassword = ConfirmPasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("Error", "Please enter a username and password.", "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlertAsync("Error", "Passwords do not match.", "OK");
            return;
        }

        try
        {
            AuthenticateRequest request = new AuthenticateRequest
            {
                Username = username,
                Password = password
            };

            HttpResponseMessage response =
                await userApiService.RegisterAsync(request);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlertAsync(
                    "Success",
                    "Your account has been created!",
                    "OK");

                await Navigation.PopAsync();
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();

                await DisplayAlertAsync(
                    "Registration Failed",
                    error,
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void BackToLoginButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
