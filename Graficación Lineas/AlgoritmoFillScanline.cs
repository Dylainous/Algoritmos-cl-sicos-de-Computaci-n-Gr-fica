using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoFillScanline
    {
        public static List<Point> FillScanline(int[,] grid, int startF, int startC)
        {
            var pasos = new List<Point>();

            int filas = grid.GetLength(0);
            int columnas = grid.GetLength(1);

            // Validación inicial
            if (startF < 0 || startF >= filas || startC < 0 || startC >= columnas)
                return pasos;
            if (grid[startF, startC] != 0)
                return pasos;

            bool[,] visitado = new bool[filas, columnas];
            Stack<(int f, int c)> stack = new Stack<(int f, int c)>();
            stack.Push((startF, startC));

            while (stack.Count > 0)
            {
                var (f, c) = stack.Pop();

                // Saltar si out of bounds, ya visitado o no es espacio libre
                if (f < 0 || f >= filas || c < 0 || c >= columnas) continue;
                if (visitado[f, c]) continue;
                if (grid[f, c] != 0) continue;

                // Encontrar el span [left..right] en la fila f que contiene c
                int left = c;
                while (left - 1 >= 0 && grid[f, left - 1] == 0 && !visitado[f, left - 1]) left--;
                int right = c;
                while (right + 1 < columnas && grid[f, right + 1] == 0 && !visitado[f, right + 1]) right++;

                // Marcar y agregar el span a pasos
                for (int x = left; x <= right; x++)
                {
                    visitado[f, x] = true;
                    pasos.Add(new Point(x, f)); 
                }

                // Para la fila de arriba y abajo: buscar segmentos no visitados dentro de [left..right]
                CheckNeighborLineAndPush(stack, grid, visitado, f - 1, left, right, filas, columnas);
                CheckNeighborLineAndPush(stack, grid, visitado, f + 1, left, right, filas, columnas);
            }

            return pasos;
        }

        // Busca segmentos libres en la fila 'row' dentro del intervalo [left..right] y empuja una semilla por segmento
        private static void CheckNeighborLineAndPush(Stack<(int f, int c)> stack, int[,] grid, bool[,] visitado, int row, int left, int right, int filas, int columnas)
        {
            if (row < 0 || row >= filas) return;

            int x = left;
            while (x <= right)
            {
                // Encontrar inicio de segmento libre
                while (x <= right && (x < 0 || x >= columnas || grid[row, x] != 0 || visitado[row, x]))
                    x++;

                if (x > right) break;

                int segLeft = x;

                // Avanzar hasta fin del segmento
                while (x <= right && x >= 0 && x < columnas && grid[row, x] == 0 && !visitado[row, x])
                    x++;

                int segRight = x - 1;

                // Empujar una semilla (tomamos el centro del segmento)
                int seedCol = (segLeft + segRight) / 2;
                stack.Push((row, seedCol));
            }
        }
    }
}