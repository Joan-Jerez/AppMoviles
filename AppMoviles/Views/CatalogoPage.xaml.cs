namespace AppMoviles.Views;

using AppMoviles.ViewModels;

public partial class CatalogoPage : ContentPage
{
    public CatalogoPage()
    {
        InitializeComponent();
        BindingContext = new CatalogoViewModel();
    }
}