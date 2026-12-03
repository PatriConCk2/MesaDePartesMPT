using System;

namespace MesaDePartesMPT
{
    static class Ordenamiento
    {
        public static void Ordenar(Expediente[] expedientes, int total)
        {
            if (total == 0)
            {
                Console.WriteLine("No hay expedientes para ordenar.");
                return;
            }

            Console.WriteLine("1. Ordenar por codigo");
            Console.WriteLine("2. Ordenar por fecha");
            Console.Write("Elija una opcion (1-2): ");
            string op = Entrada.LeerTexto();

            if (op == "1")
            {
                OrdenarPorCodigo(expedientes, total);
            }
            else if (op == "2")
            {
                OrdenarPorFecha(expedientes, total);
            }
            else
            {
                Console.WriteLine("Error: Opcion invalida.");
            }
        }

        static void OrdenarPorCodigo(Expediente[] expedientes, int total)
        {
            for (int i = 0; i < total - 1; i++)
            {
                int menor = i;
                for (int j = i + 1; j < total; j++)
                {
                    if (string.Compare(expedientes[j].Codigo, expedientes[menor].Codigo) < 0)
                    {
                        menor = j;
                    }
                }
                if (menor != i)
                {
                    Intercambiar(expedientes, i, menor);
                }
            }
            Console.WriteLine("Expedientes ordenados por codigo correctamente.");
        }

        static void OrdenarPorFecha(Expediente[] expedientes, int total)
        {
            for (int i = 0; i < total - 1; i++)
            {
                int menor = i;
                for (int j = i + 1; j < total; j++)
                {
                    if (FechaANumero(expedientes[j].Fecha) < FechaANumero(expedientes[menor].Fecha))
                    {
                        menor = j;
                    }
                }
                if (menor != i)
                {
                    Intercambiar(expedientes, i, menor);
                }
            }
            Console.WriteLine("Expedientes ordenados por fecha correctamente.");
        }

        static void Intercambiar(Expediente[] expedientes, int i, int j)
        {
            Expediente aux = expedientes[i];
            expedientes[i] = expedientes[j];
            expedientes[j] = aux;
        }

        static int FechaANumero(string fecha)
        {
            int dia = int.Parse(fecha.Substring(0, 2));
            int mes = int.Parse(fecha.Substring(3, 2));
            int anio = int.Parse(fecha.Substring(6, 4));

            mes = mes * 100;
            anio = anio * 10000;
            return anio + mes + dia;
        }
    }
}
