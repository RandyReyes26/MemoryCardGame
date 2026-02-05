using JuegoCartasMemoria.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoCartasMemoria.Patrones
{
    public class JuegoMemoria
    {
        public List<Carta> Cartas { get; private set; }
        public int Intentos { get; private set; }
        public bool JuegoFinalizado { get; private set; }

        private Carta primeraCarta;
        private Carta segundaCarta;

        public JuegoMemoria()
        {
            ReiniciarJuego();
        }

        public void ReiniciarJuego()
        {
            Cartas = CartaFactory.CrearCartas();
            Intentos = 0;
            JuegoFinalizado = false;
            primeraCarta = null;
            segundaCarta = null;
        }

        public bool VoltearCarta(Carta carta)
        {
            if (carta.EstaVolteada || segundaCarta != null)
                return false;

            carta.EstaVolteada = true;

            if (primeraCarta == null)
            {
                primeraCarta = carta;
            }
            else
            {
                segundaCarta = carta;
                Intentos++;

                if (primeraCarta.Id == segundaCarta.Id)
                {
                    //Marca como emparejadas
                    primeraCarta.Emparejada = true;
                    segundaCarta.Emparejada = true;

                    primeraCarta = null;
                    segundaCarta = null;

                    VerificarVictoria();
                    return true; // Coinciden
                }
                else
                {
                    return false; // No coinciden
                }
            }
            return true;
        }

        public void OcultarCartasNoCoincidentes()
        {
            if (segundaCarta != null && primeraCarta != null)
            {
                //Solo oculta si no están emparejadas
                if (!primeraCarta.Emparejada && !segundaCarta.Emparejada)
                {
                    primeraCarta.EstaVolteada = false;
                    segundaCarta.EstaVolteada = false;
                }

                primeraCarta = null;
                segundaCarta = null;
            }
        }

        private void VerificarVictoria()
        {
            //Usar `Emparejada` en lugar de `EstaVolteada`
            JuegoFinalizado = Cartas.TrueForAll(c => c.Emparejada);
        }
    }
}
