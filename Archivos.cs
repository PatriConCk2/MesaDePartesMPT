using System;
using System.IO;

namespace MesaDePartesMPT
{
    static class Archivos
    {
        const string ARCHIVO = "expedientes.txt";

        // Un expediente por linea, con los seis datos separados por |
        public static void Guardar(Expediente[] expedientes, int total)
        {
            using (StreamWriter archivo = new StreamWriter(ARCHIVO))
            {
                for (int i = 0; i < total; i++)
                {
                    Expediente e = expedientes[i];
                    string linea = string.Join("|", e.Codigo, e.Solicitante, e.Tipo, e.Asunto, e.Fecha, e.Estado);
                    archivo.WriteLine(linea);
                }
            }
            Console.WriteLine("Expedientes guardados en " + ARCHIVO + ": " + total);
        }

        public static void Cargar(ref Expediente[] expedientes, ref int total)
        {
            total = 0;

            if (!File.Exists(ARCHIVO))
            {
                Console.WriteLine("No hay archivo previo. Se inicia con la lista vacia.");
                return;
            }

            string[] lineas = File.ReadAllLines(ARCHIVO);
            int ignoradas = 0;

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                string[] datos = linea.Split('|');

                if (datos.Length == 6)
                {
                    if (total >= expedientes.Length)
                    {
                        Array.Resize(ref expedientes, expedientes.Length * 2);
                    }

                    expedientes[total] = new Expediente(datos[0], datos[1], datos[2], datos[3], datos[4], datos[5]);
                    total++;
                }
                else
                {
                    ignoradas++;
                }
            }

            Console.WriteLine("Expedientes cargados: " + total);
            if (ignoradas > 0)
            {
                Console.WriteLine("Lineas ignoradas por formato invalido: " + ignoradas);
            }
        }
    }
}
