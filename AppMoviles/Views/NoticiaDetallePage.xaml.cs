using AppMoviles.ViewModels;

namespace AppMoviles.Views;

public partial class NoticiaDetallePage : ContentPage
{
    public NoticiaDetallePage(int noticiaId, string linkNoticia = "")
    {
        InitializeComponent();
        var viewModel = new NoticiaDetalleViewModel(noticiaId, linkNoticia);
        BindingContext = viewModel;

        // Cargar detalle al abrir la página
        viewModel.IniciarCarga();
    }
}