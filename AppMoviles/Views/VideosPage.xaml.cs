using AppMoviles.ViewModels;

namespace AppMoviles.Views;

public partial class VideosPage : ContentPage
{
    public VideosPage()
    {
        InitializeComponent();
        BindingContext = new VideosViewModel();

        // Cargar videos al abrir la página
        var viewModel = BindingContext as VideosViewModel;
        viewModel?.CargarVideosCommand.Execute(null);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Recargar videos cada vez que se abre la página
        var viewModel = BindingContext as VideosViewModel;
        viewModel?.CargarVideosCommand.Execute(null);
    }
}