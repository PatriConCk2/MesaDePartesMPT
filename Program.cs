using System;

namespace MesaDePartesMPT
{
    class Program
    {
        const int CAPACIDAD_INICIAL = 10;

        static void Main(string[] args)
        {
            int total = 0;
            string opMenu = "0";

            Expediente[] expedientes = new Expediente[CAPACIDAD_INICIAL];

            string[] tiposTramite = new string[4];
            tiposTramite[0] = "Solicitud administrativa general (FUT)";
            tiposTramite[1] = "Licencia de funcionamiento";
            tiposTramite[2] = "Recurso o impugnacion";
            tiposTramite[3] = "Acceso a la informacion publica";

            string[] listaEstados = new string[3];
            listaEstados[0] = "Recibido";
            listaEstados[1] = "En revision";
            listaEstados[2] = "Atendido";

            Archivos.Cargar(ref expedientes, ref total);

            while (opMenu != "8")
            {
                MostrarMenu();
                Console.Write("Elija una opcion: ");
                opMenu = Entrada.LeerTexto();

                if (opMenu == "1")
                {
                    Gestion.Registrar(ref expedientes, ref total, tiposTramite);
                }
                else if (opMenu == "2")
                {
                    Gestion.BuscarExpediente(expedientes, total);
                }
                else if (opMenu == "3")
                {
                    Gestion.Listar(expedientes, total);
                }
                else if (opMenu == "4")
                {
                    Ordenamiento.Ordenar(expedientes, total);
                }
                else if (opMenu == "5")
                {
                    Gestion.Modificar(expedientes, listaEstados, total);
                }
                else if (opMenu == "6")
                {
                    Gestion.Eliminar(expedientes, ref total);
                }
                else if (opMenu == "7")
                {
                    Reportes.ResumenPorTipoYEstado(expedientes, tiposTramite, listaEstados, total);
                }
                else if (opMenu == "8")
                {
                    Archivos.Guardar(expedientes, total);
                    Console.WriteLine("Fin del programa.");
                }
                else
                {
                    Console.WriteLine("ERROR: opcion invalida. Elija un numero del 1 al 8.");
                }
                Console.WriteLine();
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("Mesa de Partes de la MPT");
            Console.WriteLine("1. Registrar expediente");
            Console.WriteLine("2. Buscar expediente por codigo");
            Console.WriteLine("3. Listar expedientes");
            Console.WriteLine("4. Ordenar expedientes");
            Console.WriteLine("5. Modificar expediente");
            Console.WriteLine("6. Eliminar expediente");
            Console.WriteLine("7. Resumen por tipo y estado");
            Console.WriteLine("8. Salir");
        }
    }
}
