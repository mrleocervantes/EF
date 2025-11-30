using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF
{
    internal class DijkstraLogic
    {
		
		public const int INFINITY = int.MaxValue;
		
		public static Dictionary<string, Dictionary<string, int>> Grafo = new Dictionary<string, Dictionary<string, int>>()
	{
        // El grafo de nuestro ejercicio (A, B, C, D, E, F, G, H)
        {"A", new Dictionary<string, int>() { {"B", 3}, {"C", 1} }},
		{"B", new Dictionary<string, int>() { {"A", 3}, {"D", 1}, {"G", 5} }},
		{"C", new Dictionary<string, int>() { {"A", 1}, {"D", 2}, {"F", 5} }},
		{"D", new Dictionary<string, int>() { {"B", 1}, {"C", 2}, {"F", 2}, {"E", 4} }},
		{"E", new Dictionary<string, int>() { {"D", 4}, {"H", 1}, {"G", 2} }},
		{"F", new Dictionary<string, int>() { {"C", 5}, {"D", 2}, {"H", 3} }},
		{"G", new Dictionary<string, int>() { {"B", 5}, {"E", 2} }},
		{"H", new Dictionary<string, int>() { {"F", 3}, {"E", 1} }}
	};

		public static (Dictionary<string, int> Distancias, Dictionary<string, string> Predecesores) EncontrarRutasMasCortas(string inicio)
		{
			
			var distancias = new Dictionary<string, int>();
			var predecesores = new Dictionary<string, string>();
			var noVisitados = new HashSet<string>(Grafo.Keys);

			
			foreach (var nodo in Grafo.Keys)
			{
				distancias[nodo] = INFINITY;
				predecesores[nodo] = null;
			}
			distancias[inicio] = 0;

			
			while (noVisitados.Count > 0)
			{
				
				string nodoActual = null;
				int menorDistancia = INFINITY;

				foreach (var nodo in noVisitados)
				{
					if (distancias.ContainsKey(nodo) && distancias[nodo] < menorDistancia)
					{
						menorDistancia = distancias[nodo];
						nodoActual = nodo;
					}
				}

				if (nodoActual == null || menorDistancia == INFINITY) break;

				noVisitados.Remove(nodoActual);

				if (Grafo.ContainsKey(nodoActual))
				{
					foreach (var vecino in Grafo[nodoActual])
					{
						string nodoVecino = vecino.Key;
						int pesoArista = vecino.Value;

						int nuevaDistancia = distancias[nodoActual] + pesoArista;

						if (nuevaDistancia < distancias[nodoVecino])
						{
							distancias[nodoVecino] = nuevaDistancia;
							predecesores[nodoVecino] = nodoActual;
						}
					}
				}
			}

			return (distancias, predecesores);
		}

		public static List<string> ReconstruirRuta(string inicio, string destino, Dictionary<string, string> predecesores)
		{
			var ruta = new List<string>();
			var actual = destino;

			while (actual != null && actual != inicio)
			{
				ruta.Add(actual);
				if (!predecesores.ContainsKey(actual)) break;
				actual = predecesores[actual];
			}

			if (actual == inicio)
			{
				ruta.Add(inicio);
				ruta.Reverse(); 
			}
			else
			{
				ruta.Clear();
			}

			return ruta;
		}

	}
}
