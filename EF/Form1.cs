using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
			InitializeComponent();
			txtNodoInicio.Text = "A";
		}

		private void btnEjecutor_Click(object sender, EventArgs e)
		{
			listBoxResultados.Items.Clear();
			lblRutaDestino.Text = "Ruta a H: ";

			string nodoInicio = txtNodoInicio.Text.Trim().ToUpper();
			string nodoDestino = "H"; 

		
			if (!DijkstraLogic.Grafo.ContainsKey(nodoInicio))
			{
				MessageBox.Show($"El nodo '{nodoInicio}' no es parte del grafo (A-H).", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var resultados = DijkstraLogic.EncontrarRutasMasCortas(nodoInicio);
			var distancias = resultados.Distancias;
			var predecesores = resultados.Predecesores;


			listBoxResultados.Items.Add("Distancia | Previo | Nodo");
			listBoxResultados.Items.Add("");

			foreach (var par in distancias.OrderBy(p => p.Key))
			{
				string destino = par.Key;
				int distancia = par.Value;
				string previo = predecesores.ContainsKey(destino) && predecesores[destino] != null
								? predecesores[destino]
								: "-";

				string lineaResultado = $"{distancia,-9} | {previo,-6} | {destino}";
				listBoxResultados.Items.Add(lineaResultado);
			}

			var rutaFinal = DijkstraLogic.ReconstruirRuta(nodoInicio, nodoDestino, predecesores);

			if (distancias.ContainsKey(nodoDestino) && distancias[nodoDestino] != DijkstraLogic.INFINITY)
			{
				lblRutaDestino.Text = $"Ruta a {nodoDestino} (Costo {distancias[nodoDestino]}): {string.Join(" -> ", rutaFinal)}";
			}
			else
			{
				lblRutaDestino.Text = $"Ruta a {nodoDestino}: Inalcanzable.";
			}
		}

	}
}
