using MauiAppHotel.Managers;
using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class CadastroEvento : ContentPage
{
    private static readonly EventoManager _eventoManager = new();

    public CadastroEvento()
    {
        InitializeComponent();

        dtpInicio.MinimumDate = DateTime.Today;
        dtpInicio.Date = DateTime.Today;

        dtpTermino.MinimumDate = DateTime.Today.AddDays(1);
        dtpTermino.Date = DateTime.Today.AddDays(1);

        stpParticipantes.Value = 1;
        lblParticipantes.Text = "1";

        AtualizarPreview();
    }

    private void OnInicioChanged(object sender, DateChangedEventArgs e)
    {
        dtpTermino.MinimumDate = e.NewDate?.AddDays(1);

        if (dtpTermino.Date <= e.NewDate)
            dtpTermino.Date = e.NewDate?.AddDays(1);

        AtualizarPreview();
        ValidarVisual();
    }

    private void OnCamposAlterados(object sender, EventArgs e)
    {
        lblParticipantes.Text = ((int)stpParticipantes.Value).ToString();
        AtualizarPreview();
        ValidarVisual();
    }

    private void AtualizarPreview()
    {
        try
        {
            if (!double.TryParse(txtCustoParticipante.Text?.Replace(".", ","),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out double custo))
            {
                custo = 0;
            }

            var evento = new Evento
            {
                NomeEvento = txtNomeEvento.Text ?? string.Empty,
                DataInicio = (DateTime)dtpInicio.Date,
                DataTermino = (DateTime)dtpTermino.Date,
                NumeroParticipantes = (int)stpParticipantes.Value,
                LocalEvento = txtLocalEvento.Text ?? string.Empty,
                CustoPorParticipante = custo
            };

            lblPreview.Text = $"R$ {evento.CustoTotal:F2}";
            lblDuracao.Text = $"Duração: {evento.DuracaoEmDias} dias";
            lblStatus.Text = "";
        }
        catch (Exception ex)
        {
            lblPreview.Text = "R$ 0,00";
            lblDuracao.Text = "Duração: 0 dias";
            lblStatus.Text = ex.Message;
        }
    }

    private void ValidarVisual()
    {
        bool nomeOk = !string.IsNullOrWhiteSpace(txtNomeEvento.Text);
        bool localOk = !string.IsNullOrWhiteSpace(txtLocalEvento.Text);
        bool datasOk = dtpTermino.Date >= dtpInicio.Date;
        bool participantesOk = (int)stpParticipantes.Value > 0;
        bool custoOk = double.TryParse(txtCustoParticipante.Text?.Replace(".", ","),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.CurrentCulture,
            out double custo) && custo >= 0;

        lblStatus.Text = !nomeOk
            ? "Informe o nome do evento."
            : !localOk
                ? "Informe o local do evento."
                : !participantesOk
                    ? "Informe o número de participantes."
                    : !datasOk
                        ? "A data de término deve ser maior ou igual à de início."
                        : !custoOk
                            ? "Informe um custo válido por participante."
                            : "";
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtNomeEvento.Text))
                throw new ArgumentException("Informe o nome do evento.");

            if (string.IsNullOrWhiteSpace(txtLocalEvento.Text))
                throw new ArgumentException("Informe o local do evento.");

            if (!double.TryParse(txtCustoParticipante.Text?.Replace(".", ","),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out double custo))
                throw new ArgumentException("Informe um custo válido por participante.");

            var evento = new Evento
            {
                NomeEvento = txtNomeEvento.Text!,
                DataInicio = (DateTime)dtpInicio.Date,
                DataTermino = (DateTime)dtpTermino.Date,
                NumeroParticipantes = (int)stpParticipantes.Value,
                LocalEvento = txtLocalEvento.Text!,
                CustoPorParticipante = custo
            };

            _eventoManager.Adicionar(evento);
            await Navigation.PushAsync(new EventoResumo { BindingContext = evento });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Atenção", ex.Message, "OK");
        }
    }

    private async void OnVerEventosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaEventos(_eventoManager));
    }

    private async void OnVoltarHospedagemClicked(object sender, EventArgs e)
    {
        // Se quiser voltar para a tela anterior na pilha de navegação:
        await Navigation.PopAsync();

        // Se quiser abrir diretamente a tela ContratacaoHospedagem:
        // await Navigation.PushAsync(new ContratacaoHospedagem());
    }

    private void OnLimparClicked(object sender, EventArgs e)
    {
        // Limpa os campos do formulário
        txtNomeEvento.Text = string.Empty;
        dtpInicio.Date = DateTime.Today;
        dtpTermino.Date = DateTime.Today;
        stpParticipantes.Value = 1;
        lblParticipantes.Text = "1";
        txtCustoParticipante.Text = string.Empty;
        txtLocalEvento.Text = string.Empty;

        // Reseta os labels
        lblDuracao.Text = "Duração: 0 dias";
        lblPreview.Text = "R$ 0,00";
        lblStatus.Text = string.Empty;
    }

}