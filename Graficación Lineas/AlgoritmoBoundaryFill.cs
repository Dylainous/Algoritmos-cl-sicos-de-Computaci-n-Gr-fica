using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoBoundaryFill
    {
        public static List<Point> BoundaryFill(int[,] grid, int startF, int startC)
        {
            int filas = grid.GetLength(0);
            int columnas = grid.GetLength(1);

            List<Point> pasos = new List<Point>();
            bool[,] visitado = new bool[filas, columnas];
            Stack<Point> pila = new Stack<Point>();

            if (grid[startF, startC] != 0)
                return pasos;

            pila.Push(new Point(startC, startF));

            while (pila.Count > 0)
            {
                Point p = pila.Pop();
                int c = p.X;
                int f = p.Y;

                if (f < 0 || f >= filas || c < 0 || c >= columnas) continue;
                if (visitado[f, c]) continue;
                if (grid[f, c] == 1) continue;  // borde

                visitado[f, c] = true;
                pasos.Add(new Point(c, f));

                // 4 direcciones
                pila.Push(new Point(c, f - 1)); // arriba
                pila.Push(new Point(c + 1, f)); // derecha
                pila.Push(new Point(c, f + 1)); // abajo
                pila.Push(new Point(c - 1, f)); // izquierda
            }

            return pasos;
        }
    }
}
