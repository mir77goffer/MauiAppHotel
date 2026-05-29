namespace MauiAppHotel.Models
{
    public class Evento
    {
        private string _nomeEvento = string.Empty;
        private DateTime _dataInicio;
        private DateTime _dataTermino;
        private int _numeroParticipantes;
        private string _localEvento = string.Empty;
        private double _custoPorParticipante;

        public string NomeEvento
        {
            get => _nomeEvento;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome do evento é obrigatório.");
                _nomeEvento = value;
            }
        }

        public DateTime DataInicio
        {
            get => _dataInicio;
            set => _dataInicio = value.Date;
        }

        public DateTime DataTermino
        {
            get => _dataTermino;
            set
            {
                if (_dataInicio != default && value.Date < _dataInicio.Date)
                    throw new ArgumentException("A data de término deve ser maior ou igual à data de início.");
                _dataTermino = value.Date;
            }
        }

        public int NumeroParticipantes
        {
            get => _numeroParticipantes;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("O número de participantes deve ser maior que zero.");
                _numeroParticipantes = value;
            }
        }

        public string LocalEvento
        {
            get => _localEvento;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O local do evento é obrigatório.");
                _localEvento = value;
            }
        }

        public double CustoPorParticipante
        {
            get => _custoPorParticipante;
            set
            {
                if (value < 0)
                    throw new ArgumentException("O custo por participante não pode ser negativo.");
                _custoPorParticipante = value;
            }
        }

        public TimeSpan Duracao => DataTermino.Date - DataInicio.Date;

        public int DuracaoEmDias
        {
            get
            {
                var dias = (DataTermino.Date - DataInicio.Date).Days;
                return dias < 0 ? 0 : dias + 1;
            }
        }

        public double CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}