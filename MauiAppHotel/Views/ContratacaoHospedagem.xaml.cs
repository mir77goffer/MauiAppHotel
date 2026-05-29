using MauiAppHotel.Managers;
using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    private static readonly ReservaManager _reservaManager = new();

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        pck_quarto.ItemsSource = new List<string> { "Suíte Luxo", "Quarto Standard" };

        dtpck_checkin.MinimumDate = DateTime.Today;
        dtpck_checkin.Date = DateTime.Today;

        dtpck_checkout.MinimumDate = DateTime.Today.AddDays(1);
        dtpck_checkout.Date = DateTime.Today.AddDays(1);


        // Não selecionar nada inicialmente
        pck_quarto.SelectedIndex = -1;

        AtualizarPreview();
    }

    private void OnCamposAlterados(object sender, EventArgs e)
    {
        AtualizarPreview();
        ValidarVisual();
    }

    private void OnCheckinChanged(object sender, DateChangedEventArgs e)
    {
        dtpck_checkout.MinimumDate = e.NewDate?.AddDays(1);

        if (dtpck_checkout.Date <= e.NewDate)
            dtpck_checkout.Date = e.NewDate?.AddDays(1);

        AtualizarPreview();
        ValidarVisual();
    }

    private void AtualizarPreview()
    {
        try
        {
            if (pck_quarto.SelectedItem is not string quarto)
            {
                lblValorPreview.Text = "R$ 0,00";
                lblStatus.Text = "";
                return;
            }

            var hospedagem = new Hospedagem
            {
                Quarto = quarto,
                QuantidadeAdultos = (int)stp_adultos.Value,
                QuantidadeCriancas = (int)stp_criancas.Value,
                DataCheckin = (DateTime)dtpck_checkin.Date,
                DataCheckout = (DateTime)dtpck_checkout.Date
            };

            lblValorPreview.Text = $"R$ {hospedagem.ValorTotal:F2}";
            lblStatus.Text = "";
        }
        catch (Exception ex)
        {
            lblValorPreview.Text = "R$ 0,00";
            lblStatus.Text = ex.Message;
        }
    }

    private void ValidarVisual()
    {
        bool quartoOk = pck_quarto.SelectedItem is not null;
        bool pessoasOk = ((int)stp_adultos.Value > 0 || (int)stp_criancas.Value > 0);
        bool datasOk = dtpck_checkout.Date > dtpck_checkin.Date;

        pck_quarto.BackgroundColor = quartoOk ? Colors.White : Colors.MistyRose;
        dtpck_checkin.BackgroundColor = datasOk ? Colors.White : Colors.MistyRose;
        dtpck_checkout.BackgroundColor = datasOk ? Colors.White : Colors.MistyRose;

        lblStatus.Text = !quartoOk
            ? "Selecione uma acomodação."
            : !pessoasOk
                ? "Informe pelo menos 1 adulto ou 1 criança."
                : !datasOk
                    ? "A data de check-out deve ser maior que a de check-in."
                    : "";
    }

    private async void OnAvancarClicked(object sender, EventArgs e)
    {
        try
        {
            if (pck_quarto.SelectedItem is not string quarto)
                throw new ArgumentException("Selecione uma acomodação.");

            int adultos = (int)stp_adultos.Value;
            int criancas = (int)stp_criancas.Value;

            if (adultos == 0 && criancas == 0)
                throw new ArgumentException("Informe pelo menos 1 adulto ou 1 criança.");

            var hospedagem = new Hospedagem
            {
                Quarto = quarto,
                QuantidadeAdultos = adultos,
                QuantidadeCriancas = criancas,
                DataCheckin = (DateTime)dtpck_checkin.Date,
                DataCheckout = (DateTime)dtpck_checkout.Date
            };

            _reservaManager.Adicionar(hospedagem);
            await Navigation.PushAsync(new HospedagemContratada { BindingContext = hospedagem });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Atenção", ex.Message, "OK");
        }
    }

    private void OnLimparClicked(object sender, EventArgs e)
    {
        stp_adultos.Value = 0;
        stp_criancas.Value = 0;
        pck_quarto.SelectedIndex = 0;
        dtpck_checkin.Date = DateTime.Today;
        dtpck_checkout.Date = DateTime.Today.AddDays(1);
        lblValorPreview.Text = "R$ 0,00";
        lblStatus.Text = "";
        ValidarVisual();
        AtualizarPreview();
    }

    private async void OnVerReservasClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaReservas(_reservaManager));
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }

    private async void OnEventoClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CadastroEvento());
    }

}