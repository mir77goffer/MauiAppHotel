namespace MauiAppHotel.Models
{
    public class Hospedagem
    {
        private string _quarto = string.Empty;
        private int _quantidadeAdultos;
        private int _quantidadeCriancas;
        private DateTime _dataCheckin;
        private DateTime _dataCheckout;

        public string Quarto
        {
            get => _quarto;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O quarto é obrigatório.");

                if (value != "Suíte Luxo" && value != "Quarto Standard")
                    throw new ArgumentException("O quarto deve ser 'Suíte Luxo' ou 'Quarto Standard'.");

                _quarto = value;
            }
        }

        public int QuantidadeAdultos
        {
            get => _quantidadeAdultos;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentException("A quantidade de adultos deve estar entre 0 e 10.");

                _quantidadeAdultos = value;
            }
        }

        public int QuantidadeCriancas
        {
            get => _quantidadeCriancas;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentException("A quantidade de crianças deve estar entre 0 e 10.");

                _quantidadeCriancas = value;
            }
        }

        public DateTime DataCheckin
        {
            get => _dataCheckin;
            set
            {
                if (value.Date < DateTime.Today)
                    throw new ArgumentException("A data de check-in não pode ser anterior à data atual.");

                _dataCheckin = value.Date;
            }
        }

        public DateTime DataCheckout
        {
            get => _dataCheckout;
            set
            {
                if (_dataCheckin != default && value.Date <= _dataCheckin.Date)
                    throw new ArgumentException("A data de check-out deve ser maior que a data de check-in.");

                _dataCheckout = value.Date;
            }
        }

        public double ValorTotal => CalcularValor();

        private double CalcularValor()
        {
            int dias = (DataCheckout.Date - DataCheckin.Date).Days;
            if (dias <= 0) dias = 1;

            double diaria = Quarto == "Suíte Luxo" ? 250.0 : 150.0;
            double fatorPessoas = QuantidadeAdultos + (QuantidadeCriancas * 0.5);

            if (fatorPessoas <= 0)
                fatorPessoas = 0;

            return dias * diaria * fatorPessoas;
        }
    }
}