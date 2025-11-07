using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjHeap1
{
    class MaxHeap
    {
        private List<int> heap = new List<int>();

        // Insertar elemento
        public void Insert(int valor)
        {
            heap.Add(valor);
            int i = heap.Count - 1;
            while (i > 0 && heap[(i - 1) / 2] < heap[i])
            {
                int temp = heap[i];
                heap[i] = heap[(i - 1) / 2];
                heap[(i - 1) / 2] = temp;
                i = (i - 1) / 2;
            }
        }

        // Obtener máximo
        public int GetMax()
        {
            if (heap.Count == 0) throw new InvalidOperationException("Heap vacío");
            return heap[0];
        }

        // Mostrar elementos
        public void Mostrar()
        {
            Console.WriteLine("Heap actual: " + string.Join(", ", heap));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MaxHeap heap = new MaxHeap();
            heap.Insert(10);
            heap.Insert(5);
            heap.Insert(20);
            heap.Insert(15);

            heap.Mostrar();
            Console.WriteLine("Máximo elemento: " + heap.GetMax());
        }
    }
}
