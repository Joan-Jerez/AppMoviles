using AppMoviles.ViewModels;

namespace AppMoviles.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
		BindingContext = new HomeViewModel();
		
		// Cargar perfil al abrir la página
		var viewModel = BindingContext as HomeViewModel;
		viewModel?.CargarPerfilCommand.Execute(null);
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		// Recargar perfil cada vez que se abre la página
		var viewModel = BindingContext as HomeViewModel;
		viewModel?.CargarPerfilCommand.Execute(null);
	}

	private async void OnVehiculosHeaderTapped(object sender, TappedEventArgs e)
	{
		bool isVisible = VehiculosContent.IsVisible;
		VehiculosContent.IsVisible = !isVisible;
		
		// Animar el icono
		await VehiculosIcon.RotateTo(isVisible ? 0 : 180, 300);
	}

	private async void OnComunidadHeaderTapped(object sender, TappedEventArgs e)
	{
		bool isVisible = ComunidadContent.IsVisible;
		ComunidadContent.IsVisible = !isVisible;
		
		// Animar el icono
		await ComunidadIcon.RotateTo(isVisible ? 0 : 180, 300);
	}
}