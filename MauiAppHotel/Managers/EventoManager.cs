using MauiAppHotel.Models;

namespace MauiAppHotel.Managers
{
    public class EventoManager
    {
        private readonly List<Evento> _eventos = new();

        public IReadOnlyList<Evento> Eventos => _eventos;

        public void Adicionar(Evento evento)
        {
            _eventos.Add(evento);
        }

        public int Total => _eventos.Count;

        public double CustoGeral => _eventos.Sum(e => e.CustoTotal);
    }
}