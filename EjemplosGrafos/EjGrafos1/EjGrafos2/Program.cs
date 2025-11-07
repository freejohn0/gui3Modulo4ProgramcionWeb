using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjGrafos2
{
    internal class Program
    {
        class GrafoMatriz
        {
            private int[,] matriz;
            private int numVertices;

            public GrafoMatriz(int vertices)
            {
                numVertices = vertices;
                matriz = new int[vertices, vertices];
            }

            // Agregar una arista entre dos vértices
            public void AgregarArista(int origen, int destino)
            {
                if (origen >= 0 && destino >= 0 && origen < numVertices && destino < numVertices)
                {
                    matriz[origen, destino] = 1;  // Grafo dirigido
                    matriz[destino, origen] = 1;  // Si deseas hacerlo no dirigido
                }
            }

            // Mostrar la matriz de adyacencia
            public void MostrarMatriz()
            {
                Console.WriteLine("\n--- Matriz de Adyacencia ---");
                Console.Write("    ");
                for (int i = 0; i < numVertices; i++)
                    Console.Write($"{i} ");
                Console.WriteLine("\n");

                for (int i = 0; i < numVertices; i++)
                {
                    Console.Write($"{i}:  ");
                    for (int j = 0; j < numVertices; j++)
                        Console.Write($"{matriz[i, j]} ");
                    Console.WriteLine();
                }
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Ingrese el número de vértices del grafo: ");
            int n = int.Parse(Console.ReadLine());
            GrafoMatriz grafo = new GrafoMatriz(n);

            // Agregar aristas manualmente (puedes personalizarlo)
            grafo.AgregarArista(0, 1);
            grafo.AgregarArista(0, 2);
            grafo.AgregarArista(1, 3);
            grafo.AgregarArista(2, 3);
            grafo.AgregarArista(3, 4);

            grafo.MostrarMatriz();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
