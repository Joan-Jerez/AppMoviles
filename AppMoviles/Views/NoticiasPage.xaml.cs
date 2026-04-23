using AppMoviles.ViewModels;

namespace AppMoviles.Views;

public partial class NoticiasPage : ContentPage
{
    public NoticiasPage()
    {
        InitializeComponent();
        BindingContext = new NoticiasViewModel();

        // Cargar noticias al abrir la página
        var viewModel = BindingContext as NoticiasViewModel;
        viewModel?.CargarNoticiasCommand.Execute(null);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Recargar noticias cada vez que se abre la página
        var viewModel = BindingContext as NoticiasViewModel;
        viewModel?.CargarNoticiasCommand.Execute(null);
    }
}