using JuegoCartasMemoria.Clases;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoCartasMemoria.Patrones
{
    public static class CartaFactory
    {
        private static IEnumerable<Image> Imagenes
        {
            get
            {
                return new Image[]
                {
                    Properties.Resources.img1,
                    Properties.Resources.img2,
                    Properties.Resources.img3,
                    Properties.Resources.img4,
                    Properties.Resources.img5,
                    Properties.Resources.img6,
                    Properties.Resources.img7,
                    Properties.Resources.img8
                };
            }
        }

        public static List<Carta> CrearCartas()
        {
            List<Carta> cartas = new List<Carta>();
            List<Image> imagenesDuplicadas = Imagenes.ToList();

            //Duplica imágenes, asignando correctamente los id
            int id = 0;
            foreach (var imagen in imagenesDuplicadas)
            {
                cartas.Add(new Carta(id, imagen));
                cartas.Add(new Carta(id, imagen)); // duplica con la misma foto
                id++; // Solo incrementamos después de cada par
            }

            // Mezclar cartas
            Random rnd = new Random();
            cartas = cartas.OrderBy(x => rnd.Next()).ToList();

            return cartas;
        }
    }
}
