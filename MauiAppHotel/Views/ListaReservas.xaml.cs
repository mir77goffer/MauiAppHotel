using MauiAppHotel.Managers;

namespace MauiAppHotel.Views;

public partial class ListaReservas : ContentPage
{
    private readonly ReservaManager _manager;

    public ListaReservas(ReservaManager manager)
    {
        InitializeComponent();
        _manager = manager;
        cvReservas.ItemsSource = _manager.Reservas;
        lblTotalReservas.Text = $"Total de Reservas: {_manager.Total}";
        lblValorTotal.Text = $"Valor Total: R$ {_manager.TotalGeral:F2}";
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}