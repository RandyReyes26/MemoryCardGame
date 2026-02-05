using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoCartasMemoria.Clases
{
    public class Carta
    {
        public int Id { get; }
        public Image Imagen { get; set; }
        public bool EstaVolteada {  get; set; }
        public bool Emparejada {  get; set; }

        public static Image Reverso { get; set; } = Properties.Resources.question;

        public Carta(int id, Image imagen)
        {
            Id = id;
            Imagen = imagen;
            EstaVolteada = false;
            Emparejada = false; //inicia como no emparejada
        }
    }
}
