using MauiAppHotel.Managers;

namespace MauiAppHotel.Views;

public partial class ListaEventos : ContentPage
{
    private readonly EventoManager _manager;

    public ListaEventos(EventoManager manager)
    {
        InitializeComponent();
        _manager = manager;

        cvEventos.ItemsSource = _manager.Eventos;
        lblTotalEventos.Text = $"Total de Eventos: {_manager.Total}";
        lblCustoGeral.Text = $"Custo Geral: R$ {_manager.CustoGeral:F2}";
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}