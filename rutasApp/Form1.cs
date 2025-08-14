using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace rutasApp
{
    public partial class Form1 : Form
    {
        private Grafo grafo;
        private Dictionary<string, Point> coordenadas;
        private List<string> ultimaRuta;

        public Form1()
        {
            InitializeComponent();
            grafo = new Grafo();
            ultimaRuta = new List<string>();

            cmbOrigen.Items.AddRange(grafo.ObtenerNombres().ToArray());
            cmbDestino.Items.AddRange(grafo.ObtenerNombres().ToArray());
            txtResultado.ReadOnly = true;
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Multiline = true;

            if (File.Exists("ciudad_mapa.png"))
                picMapa.Image = Image.FromFile("ciudad_mapa.png");





            InicializarCoordenadas();
        }

        private void InicializarCoordenadas()
        {
            coordenadas = new Dictionary<string, Point>
            {
                { "Parque Norte", new Point(80, 50) },
                { "Familia Rodriguez", new Point(140, 60) },
                { "UCR", new Point(200, 70) },
                { "Familia Herrera", new Point(260, 80) },
                { "Clinica", new Point(300, 120) },
                { "UH", new Point(160, 150) },
                { "Familia Perez", new Point(100, 160) },
                { "Parque Central", new Point(220, 160) },
                { "Clinica 2", new Point(260, 130) },
                { "Familia Lopez 1", new Point(90, 220) },
                { "Iglesia", new Point(220, 220) },
                { "Centro Comercial 2", new Point(270, 250) },
                { "Centro Comercial 1", new Point(300, 200) },
                { "Parque Sur", new Point(260, 280) },
                { "Familia Lopez 2", new Point(130, 270) }
            };
        }

        private void btnDijkstra_Click(object sender, EventArgs e)
        {
            string origen = cmbOrigen.Text;
            string destino = cmbDestino.Text;
            if (origen == "" || destino == "")
            {
                MessageBox.Show("Seleccione origen y destino.");
                return;
            }

            string resultado = grafo.Dijkstra(origen, destino);
            txtResultado.Text = resultado;
            ultimaRuta = grafo.ObtenerUltimaRuta();
            DibujarRuta(ultimaRuta);
        }

        private void btnFloyd_Click(object sender, EventArgs e)
        {
            txtResultado.Text = grafo.Floyd();
        }

        private void btnWarshall_Click(object sender, EventArgs e)
        {
            txtResultado.Text = grafo.Warshall();
        }

        private void DibujarRuta(List<string> lugares)
        {
            if (!File.Exists("ciudad_mapa.png")) return;

            Bitmap mapa = new Bitmap("ciudad_mapa.png");
            using (Graphics g = Graphics.FromImage(mapa))
            {
                Pen lapiz = new Pen(Color.Red, 3);
                for (int i = 0; i < lugares.Count - 1; i++)
                {
                    if (coordenadas.ContainsKey(lugares[i]) && coordenadas.ContainsKey(lugares[i + 1]))
                    {
                        Point p1 = coordenadas[lugares[i]];
                        Point p2 = coordenadas[lugares[i + 1]];
                        g.DrawLine(lapiz, p1, p2);
                    }
                }
            }
            picMapa.Image = mapa;
        }
    }
}
