using AppMoviles.ViewModels;

namespace AppMoviles.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
        BindingContext = new ProfileViewModel();
        
        // Cargar perfil cuando se abre la página
        var viewModel = BindingContext as ProfileViewModel;
        viewModel?.CargarPerfilCommand.Execute(null);
    }
}