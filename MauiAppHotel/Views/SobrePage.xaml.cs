namespace MauiAppHotel.Views;

public partial class SobrePage : ContentPage
{
    public SobrePage()
    {
        InitializeComponent();
    }

    private async void OnFecharClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}