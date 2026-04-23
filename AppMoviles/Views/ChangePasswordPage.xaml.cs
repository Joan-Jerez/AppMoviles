using AppMoviles.ViewModels;

namespace AppMoviles.Views;

public partial class ChangePasswordPage : ContentPage
{
    public ChangePasswordPage()
    {
        InitializeComponent();
        BindingContext = new ChangePasswordViewModel();
    }
}