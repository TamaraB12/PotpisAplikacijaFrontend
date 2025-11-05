using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace AplikacijaPotpis.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void OnDocumentsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Dokumenti", "Otvara se lista dokumenata...", "OK");
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Profil", "Otvara se profil korisnika...", "OK");
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Podešavanja", "Otvaraju se podešavanja...", "OK");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            // Vra?a korisnika na LoginPage
            await Navigation.PopToRootAsync();
        }
    }
}