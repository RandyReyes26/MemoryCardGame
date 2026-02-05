using JuegoCartasMemoria.Clases;
using JuegoCartasMemoria.Patrones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoCartasMemoria
{
    public partial class frmJuego : Form
    {
        private JuegoMemoria juego; // Instancia del juego
        private List<PictureBox> pictureBoxes; // Lista de PictureBox
        private Carta primeraCarta, segundaCarta; // Cartas seleccionadas
        private int tiempoRestante;
        private const int tiempoInicial = 600; // Tiempo en segundos
        private PictureBox primeraPictureBox, segundaPictureBox; // PictureBox seleccionados
        public frmJuego()
        {
            InitializeComponent();
            InicializarJuego();
        }
        private void InicializarJuego()
        {
            juego = new JuegoMemoria(); // Genera las cartas con el Factory
            pictureBoxes = new List<PictureBox>
            {
                card1, card2, card3, card4, card5, card6, card7, card8,
                card9, card10, card11, card12, card13, card14, card15, card16
            };

            AsignarEventosClick();
            OcultarCartas();
        }

        private void OcultarCartas()
        {
            foreach (var pictureBox in pictureBoxes)
            {
                pictureBox.Image = Properties.Resources.question; // Imagen de dorso
            }
        }


        private void AsignarEventosClick()
        {
            for (int i = 0; i < pictureBoxes.Count; i++)
            {
                pictureBoxes[i].Tag = i; // Guardar el índice de la carta
                pictureBoxes[i].Click += VoltearCarta;
            }
        }

        private void VoltearCarta(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int index = (int)pb.Tag;
            Carta cartaSeleccionada = juego.Cartas[index];

            // Si ya fue volteada, ignorar el clic
            if (pb.Image == cartaSeleccionada.Imagen) return;

            pb.Image = cartaSeleccionada.Imagen; // Mostrar la imagen real

            if (primeraCarta == null)
            {
                primeraCarta = cartaSeleccionada;
                primeraPictureBox = pb;
            }
            else
            {
                segundaCarta = cartaSeleccionada;
                segundaPictureBox = pb;

                VerificarPareja();
            }
        }

        private void VerificarVictoria()
        {
            bool todasEmparejadas = juego.Cartas.All(c => c.Emparejada);

            if (todasEmparejadas)
            {
                timerJuego.Stop();

                MessageBox.Show(
                    "¡Felicidades! 🎉\nHas emparejado todas las cartas.",
                    "¡Ganaste!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnEmpezar.Enabled = true;
            }
        }


        private void VerificarPareja()
        {
            if (primeraPictureBox == null || segundaPictureBox == null)
                return;

            if (primeraCarta.Id == segundaCarta.Id) // Si son la misma pareja
            {
                // MARCAR LAS CARTAS COMO EMPAREJADAS ANTES DE DESHABILITARLAS
                primeraCarta.Emparejada = true;
                segundaCarta.Emparejada = true;

                // Deshabilitar las imágenes para que no se puedan volver a tocar
                primeraPictureBox.Enabled = false;
                segundaPictureBox.Enabled = false;
                VerificarVictoria();


            }
            else
            {
                // Guardar referencias locales
                Carta tempPrimeraCarta = primeraCarta;
                Carta tempSegundaCarta = segundaCarta;
                PictureBox tempPrimera = primeraPictureBox;
                PictureBox tempSegunda = segundaPictureBox;

                Timer timer = new Timer { Interval = 1000 };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    timer.Dispose();


                    // Solo ocultar si las cartas NO están emparejadas
                    if (!tempPrimeraCarta.Emparejada && !tempSegundaCarta.Emparejada)
                    {
                        tempPrimera.Image = Properties.Resources.question;
                        tempSegunda.Image = Properties.Resources.question;
                    }
                };
                timer.Start();
            }

            //LIMPIAMOS VARIABLES SOLO DESPUÉS DE QUE TERMINE EL TIMER
            primeraCarta = null;
            segundaCarta = null;
            primeraPictureBox = null;
            segundaPictureBox = null;
        }

        private void timerJuego_Tick_1(object sender, EventArgs e)
        {
            if (tiempoRestante > 0)
            {
                tiempoRestante--;
                lblTiempo.Text = tiempoRestante.ToString();
            }
            else
            {
                timerJuego.Stop();
                MessageBox.Show("¡Tiempo agotado! Fin del juego.", "Juego terminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnEmpezar.Enabled = true;
            }

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal menu = new frmMenuPrincipal();
            menu.Show();
            this.Hide(); 

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ReiniciarJuego();

        }
        private void ReiniciarJuego()
        {
            // Detener el timer
            timerJuego.Stop();

            // Reiniciar tiempo
            tiempoRestante = tiempoInicial;
            lblTiempo.Text = tiempoRestante.ToString();

            // Reiniciar lógica del juego
            juego = new JuegoMemoria();

            // Limpiamos las selecciones
            primeraCarta = null;
            segundaCarta = null;
            primeraPictureBox = null;
            segundaPictureBox = null;

            // Reiniciar las cartas visualmente
            for (int i = 0; i < pictureBoxes.Count; i++)
            {
                pictureBoxes[i].Enabled = true;
                pictureBoxes[i].Image = Properties.Resources.question;
                pictureBoxes[i].Tag = i; // Reasigna el índice
            }

            // Acá iniciamos el tiempo de nuevo de cero 
            timerJuego.Start();
            btnEmpezar.Enabled = false;
        }


        private void btnEmpezar_Click_1(object sender, EventArgs e)
        {
            tiempoRestante = tiempoInicial; // Inicializa el tiempo
            lblTiempo.Text = tiempoRestante.ToString();
            timerJuego.Start();
            btnEmpezar.Enabled = false;

        }

        private void frmJuego_Load(object sender, EventArgs e)
        {

        }
    }
}
