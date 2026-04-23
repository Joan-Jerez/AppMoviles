namespace AppMoviles.Views;

using System;
using System.ComponentModel;
using AppMoviles.ViewModels;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

public partial class CatalogoDetallePage : ContentPage
{
    private readonly int _vehiculoId;
    private CatalogoDetalleViewModel? _vm;

    public CatalogoDetallePage(int vehiculoId)
    {
        InitializeComponent();
        _vehiculoId = vehiculoId;
        _vm = new CatalogoDetalleViewModel(vehiculoId);
        BindingContext = _vm;

        // Suscribimos al cambio de propiedades para poblar especificaciones cuando Vehiculo esté disponible
        if (_vm is INotifyPropertyChanged inpc)
        {
            inpc.PropertyChanged += Vm_PropertyChanged;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (_vm is INotifyPropertyChanged inpc)
        {
            inpc.PropertyChanged -= Vm_PropertyChanged;
        }
    }

    private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Usamos el nombre de la propiedad del ViewModel
        if (e.PropertyName == nameof(CatalogoDetalleViewModel.Vehiculo))
        {
            PopulateEspecificaciones();
        }
    }

    private void PopulateEspecificaciones()
    {
        // Aseguramos ejecución en UI thread
        MainThread.BeginInvokeOnMainThread(() =>
        {
            EspecificacionesContainer.Clear();

            var veh = _vm?.Vehiculo;
            if (veh?.Especificaciones == null) return;

            foreach (var spec in veh.Especificaciones)
            {
                var grid = new Grid
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = new GridLength(0.4, GridUnitType.Star) },
                        new ColumnDefinition { Width = new GridLength(0.6, GridUnitType.Star) }
                    },
                    ColumnSpacing = 10,
                    Padding = new Thickness(0)
                };

                var keyLabel = new Label
                {
                    Text = spec.Key,
                    FontSize = 14,
                    TextColor = Color.FromArgb("#666"),
                    FontAttributes = FontAttributes.Bold,
                    VerticalTextAlignment = TextAlignment.Center
                };

                var valueLabel = new Label
                {
                    Text = spec.Value?.ToString() ?? "N/A",
                    FontSize = 14,
                    TextColor = Color.FromArgb("#333"),
                    VerticalTextAlignment = TextAlignment.Center
                };

                grid.Add(keyLabel, 0, 0);
                grid.Add(valueLabel, 1, 0);

                EspecificacionesContainer.Add(grid);
            }
        });
    }
}