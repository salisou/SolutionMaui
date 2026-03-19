using HelloWorld.Models;
using HelloWorld.Pages;

namespace HelloWorld
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        List<Utenti> utenti =
        [
            new Utenti { Nome = "Marco", Password = "1234" },
            new Utenti { Nome = "Luca", Password = "5678" },
            new Utenti { Nome = "Giulia", Password = "abcd" },
            new Utenti { Nome = "Sara", Password = "efgh" }
        ];


        string nomeCorretto = "Marco";
        string passwordCorretta = "1234";

        private async void btnSalva_Clicked(object sender, EventArgs e)
        {
            string nome = _nome.Text;
            string password = _password.Text;

            // Controllo campi vuoti
            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("⚠️ Attenzione", "Inserisci nome e password", "OK");
                return;
            }

            // Controllo credenziali
            //if (_nome.Text != nomeCorretto || nome != password)
            //{
            //    await DisplayAlert("Errore", "Nome o password errati", "Riprova");
            //    return;
            //}

            // fverifica dell'utente
            var ut = utenti.FirstOrDefault(u => u.Nome == nome && u.Password == password);

            if (ut is null)
            {
                await DisplayAlert("⛔Errore", "Credenziali errate", "Riprova!");
                return;
            }

            // Login corretto
            //string nome = _nome.Text;

            // Login Ok 
            await DisplayAlert("✅ Benvenuto", $"Nel sistema scolastico {nome}", "OK");

            await Navigation.PushAsync(new HomePage());
        }

        private void btnHome_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new HomePage());
        }
    }
}
