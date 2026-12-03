using System;

namespace MesaDePartesMPT
{
    static class Reportes
    {
        public static void ResumenPorTipoYEstado(Expediente[] expedientes, string[] tiposTramite, string[] listaEstados, int total)
        {
            if (total == 0)
            {
                Console.WriteLine("No hay expedientes para resumir.");
                return;
            }

            int[,] conteo = new int[4, 3];
            int sinClasificar = 0;

            for (int i = 0; i < total; i++)
            {
                int fila = Busqueda.BuscarTexto(tiposTramite, expedientes[i].Tipo, 0);
                int col = Busqueda.BuscarTexto(listaEstados, expedientes[i].Estado, 0);

                if (fila != -1 && col != -1)
                {
                    conteo[fila, col]++;
                }
                else
                {
                    sinClasificar++;
                }
            }

            Console.WriteLine("Resumen de expedientes por tipo de tramite y estado");
            Console.WriteLine();
            Console.Write("Tipo".PadRight(40));
            for (int c = 0; c < 3; c++)
            {
                Console.Write(listaEstados[c].PadRight(13));
            }
            Console.WriteLine("Total");

            int[] totalesColumna = new int[3];
            int granTotal = 0;

            for (int f = 0; f < 4; f++)
            {
                Console.Write(tiposTramite[f].PadRight(40));
                int totalFila = 0;

                for (int c = 0; c < 3; c++)
                {
                    Console.Write(conteo[f, c].ToString().PadRight(13));
                    totalFila += conteo[f, c];
                    totalesColumna[c] += conteo[f, c];
                }

                Console.WriteLine(totalFila);
                granTotal += totalFila;
            }

            Console.Write("Total".PadRight(40));
            for (int c = 0; c < 3; c++)
            {
                Console.Write(totalesColumna[c].ToString().PadRight(13));
            }
            Console.WriteLine(granTotal);

            if (sinClasificar > 0)
            {
                Console.WriteLine("Expedientes con tipo o estado desconocido: " + sinClasificar);
            }
        }
    }
}
