// Archivo: Grafo.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace rutasApp
{
    public class Grafo
    {
        private int[,] matriz;
        private int nodos;
        private List<string> ultimaRuta;

        private Dictionary<string, int> mapaIndices = new Dictionary<string, int> {
            {"Parque Norte", 0},
            {"Familia Rodriguez", 1},
            {"UCR", 2},
            {"Familia Herrera", 3},
            {"Clinica", 4},
            {"UH", 5},
            {"Familia Perez", 6},
            {"Parque Central", 7},
            {"Clinica 2", 8},
            {"Familia Lopez 1", 9},
            {"Iglesia", 10},
            {"Centro Comercial 2", 11},
            {"Centro Comercial 1", 12},
            {"Parque Sur", 13},
            {"Familia Lopez 2", 14}
        };

        private Dictionary<int, string> mapaNombres;

        public Grafo()
        {
            mapaNombres = mapaIndices.ToDictionary(k => k.Value, v => v.Key);
            InicializarMatriz();
        }

        public List<string> ObtenerNombres() => mapaIndices.Keys.ToList();

        public List<string> ObtenerUltimaRuta() => ultimaRuta;

        private void InicializarMatriz()
        {
            nodos = 15;
            matriz = new int[15, 15];

            void Agregar(int a, int b, int peso)
            {
                matriz[a, b] = peso;
                matriz[b, a] = peso;
            }

            Agregar(0, 2, 2);
            Agregar(0, 6, 3);
            Agregar(0, 5, 4);
            Agregar(0, 1, 4);
            Agregar(5, 1, 4);
            Agregar(2, 8, 1);
            Agregar(2, 3, 3);
            Agregar(2, 4, 3);
            Agregar(3, 11, 4);
            Agregar(3, 8, 3);
            Agregar(3, 4, 4);
            Agregar(4, 8, 1);
            Agregar(4, 7, 1);
            Agregar(4, 5, 5);
            Agregar(7, 8, 2);
            Agregar(7, 5, 1);
            Agregar(7, 14, 7);
            Agregar(5, 14, 12);
            Agregar(7, 10, 4);
            Agregar(10, 8, 2);
            Agregar(10, 5, 12);
            Agregar(10, 13, 1);
            Agregar(10, 11, 1);
            Agregar(10, 12, 3);
            Agregar(11, 12, 3);
            Agregar(12, 13, 2);
            Agregar(13, 14, 1);
            Agregar(9, 14, 1);
            Agregar(6, 9, 2);
        }

        public string Dijkstra(string inicioNombre, string finNombre)
        {
            int origen = mapaIndices[inicioNombre];
            int destino = mapaIndices[finNombre];

            int[] dist = new int[nodos];
            bool[] visitado = new bool[nodos];
            int[] previo = new int[nodos];

            for (int i = 0; i < nodos; i++)
            {
                dist[i] = int.MaxValue;
                visitado[i] = false;
                previo[i] = -1;
            }

            dist[origen] = 0;

            for (int count = 0; count < nodos - 1; count++)
            {
                int u = MinDistancia(dist, visitado);
                if (u == -1) break;
                visitado[u] = true;

                for (int v = 0; v < nodos; v++)
                {
                    if (!visitado[v] && matriz[u, v] > 0 &&
                        dist[u] != int.MaxValue && dist[u] + matriz[u, v] < dist[v])
                    {
                        dist[v] = dist[u] + matriz[u, v];
                        previo[v] = u;
                    }
                }
            }

            if (dist[destino] == int.MaxValue)
                return "No existe una ruta.";

            ultimaRuta = ReconstruirRuta(previo, destino);
            return "Ruta más corta: " + string.Join(" -> ", ultimaRuta) +
                   Environment.NewLine + $"\nDistancia total: {dist[destino]}";
        }

        private List<string> ReconstruirRuta(int[] previo, int destino)
        {
            List<string> ruta = new List<string>();
            while (destino != -1)
            {
                ruta.Insert(0, mapaNombres[destino]);
                destino = previo[destino];
            }
            return ruta;
        }

        private int MinDistancia(int[] dist, bool[] visitado)
        {
            int min = int.MaxValue, min_index = -1;
            for (int v = 0; v < nodos; v++)
            {
                if (!visitado[v] && dist[v] <= min)
                {
                    min = dist[v];
                    min_index = v;
                }
            }
            return min_index;
        }

        public string Warshall()
        {
            bool[,] alcance = new bool[nodos, nodos];
            for (int i = 0; i < nodos; i++)
                for (int j = 0; j < nodos; j++)
                    alcance[i, j] = matriz[i, j] > 0;

            for (int k = 0; k < nodos; k++)
                for (int i = 0; i < nodos; i++)
                    for (int j = 0; j < nodos; j++)
                        alcance[i, j] = alcance[i, j] || (alcance[i, k] && alcance[k, j]);

            string resultado = "Matriz de Alcance (1 = Hay Camino y 0 = No hay camino):\n" + Environment.NewLine;
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                    resultado += (alcance[i, j] ? "1 " : "0 ");
                resultado += "\n";
            }
            return resultado;
        }

        public string Floyd()
        {
            int[,] dist = new int[nodos, nodos];
            int[,] next = new int[nodos, nodos];

            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    dist[i, j] = (i == j) ? 0 : (matriz[i, j] > 0 ? matriz[i, j] : int.MaxValue);
                    next[i, j] = (matriz[i, j] > 0) ? j : -1;
                }
            }

            for (int k = 0; k < nodos; k++)
                for (int i = 0; i < nodos; i++)
                    for (int j = 0; j < nodos; j++)
                        if (dist[i, k] != int.MaxValue && dist[k, j] != int.MaxValue &&
                            dist[i, k] + dist[k, j] < dist[i, j])
                        {
                            dist[i, j] = dist[i, k] + dist[k, j];
                            next[i, j] = next[i, k];
                        }

            string resultado = "[Floyd] Todas las rutas más cortas:\n" + Environment.NewLine;
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    if (i != j && dist[i, j] != int.MaxValue)
                    {
                        resultado += $"Ruta de {mapaNombres[i]} a {mapaNombres[j]} (dist: {dist[i, j]}): ";
                        resultado += MostrarRutaFloyd(next, i, j) + Environment.NewLine; 
                    }
                }
            }

            return resultado;
        }

        private string MostrarRutaFloyd(int[,] next, int u, int v)
        {
            if (next[u, v] == -1) return "No hay ruta.";
            List<string> ruta = new List<string> { mapaNombres[u] };
            while (u != v)
            {
                u = next[u, v];
                ruta.Add(mapaNombres[u]);
            }
            return string.Join(" -> ", ruta);
        }
    }
}
