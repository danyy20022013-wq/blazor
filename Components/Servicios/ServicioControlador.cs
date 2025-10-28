using System.Runtime.CompilerServices;
using blazor.Components.Data;


namespace blazor.Components.Servicios
{
    public class ServicioControlador
    {
        private readonly ServicioJuegos _ServicioJuegos;


        public ServicioControlador(ServicioJuegos ServicioJuegos)
        {
            _ServicioJuegos= ServicioJuegos;
        }
        public async Task<List<Juego>> ObtenerJuegos()
        {
            return await _ServicioJuegos.ObtenerJuegos();
        }
        public async Task AgregarJuego (Juego juego)
        {
                juego.Identificador = await GenerarNuevoID();
            _ServicioJuegos.AgregarJuego(juego);

        }

        private async Task<int> GenerarNuevoID()
        {
            var juegos = await _ServicioJuegos.ObtenerJuegos();
            return juegos.Any() ? juegos.Max(t => t.Identificador) + 1 : 1; 
        }
    }
}
