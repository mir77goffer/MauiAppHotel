namespace MauiAppHotel.Views;

public partial class EventoResumo : ContentPage
{
    public EventoResumo()
    {
        InitializeComponent();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}