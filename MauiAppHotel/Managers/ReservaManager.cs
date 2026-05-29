using MauiAppHotel.Models;

namespace MauiAppHotel.Managers
{
    public class ReservaManager
    {
        private readonly List<Hospedagem> _reservas = new();

        public IReadOnlyList<Hospedagem> Reservas => _reservas;

        public void Adicionar(Hospedagem hospedagem)
        {
            _reservas.Add(hospedagem);
        }

        public int Total => _reservas.Count;

        public double TotalGeral => _reservas.Sum(r => r.ValorTotal);
    }
}