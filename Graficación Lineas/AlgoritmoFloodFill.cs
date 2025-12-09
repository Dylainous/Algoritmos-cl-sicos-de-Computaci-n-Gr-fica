using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace Graficación_Lineas
{
    internal class AlgoritmoFloodFill
    {
        public static List<Point> FloodFill(int[,] grid, int startX, int startY)
        {
            List<Point> pasos = new List<Point>();
            int filas = grid.GetLength(0);
            int columnas = grid.GetLength(1);

            bool[,] visitado = new bool[filas, columnas];

            void DFS(int x, int y)
            {
                // Límite
                if (x < 0 || x >= filas || y < 0 || y >= columnas)
                    return;

                // No se rellena si es borde o ya visitado
                if (grid[x, y] != 0 || visitado[x, y])
                    return;

                // Marcar visita
                visitado[x, y] = true;

                // Registrar paso
                pasos.Add(new Point(y, x));
             
                // Orden de prioridad:
                // Arriba
                DFS(x - 1, y);

                // Derecha
                DFS(x, y + 1);

                // Abajo
                DFS(x + 1, y);

                // Izquierda
                DFS(x, y - 1);
            }

            DFS(startY, startX);
            return pasos;
        }
    }
}
