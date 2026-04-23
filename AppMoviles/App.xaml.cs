using AppMoviles.Helpers;
using AppMoviles.Views;

namespace AppMoviles
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Lógica de navegación basada en el token
            var token = TokenStorage.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                MainPage = new NavigationPage(new LoginPage());
            }
            else
            {
                MainPage = new NavigationPage(new HomePage());
            }
        }
    }
}
