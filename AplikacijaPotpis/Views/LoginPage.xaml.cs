using Microsoft.Maui.Controls;

namespace AplikacijaPotpis.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }
 
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            // Primer jednostavne validacije
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry?.Text))
            {
                await DisplayAlert("Error", "Please enter username and password", "OK");
                return;
            }

            // Navigacija na HomePage
            await Navigation.PushAsync(new HomePage());
        }
    }
}