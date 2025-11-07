using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjGrafos1
{
    class Grafo
    {
        private Dictionary<int, List<int>> adyacencia;

        public Grafo()
        {
            adyacencia = new Dictionary<int, List<int>>();
        }

        // Agregar un nuevo vértice si no existe
        public void AgregarVertice(int v)
        {
            if (!adyacencia.ContainsKey(v))
                adyacencia[v] = new List<int>();
        }

        // Agregar una arista (conexión) entre dos vértices
        public void AgregarArista(int origen, int destino)
        {
            AgregarVertice(origen);
            AgregarVertice(destino);
            adyacencia[origen].Add(destino);
        }

        // Mostrar el grafo en consola
        public void MostrarGrafo()
        {
            Console.WriteLine("\n--- Representación del Grafo ---");
            foreach (var vertice in adyacencia)
            {
                Console.Write($"Vértice {vertice.Key}: ");
                foreach (var ady in vertice.Value)
                    Console.Write($"{ady} ");
                Console.WriteLine();
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo grafo = new Grafo();

            // Agregar vértices y aristas manualmente
            grafo.AgregarArista(1, 2);
            grafo.AgregarArista(1, 3);
            grafo.AgregarArista(2, 4);
            grafo.AgregarArista(3, 4);
            grafo.AgregarArista(4, 5);

            // Mostrar el grafo
            grafo.MostrarGrafo();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
