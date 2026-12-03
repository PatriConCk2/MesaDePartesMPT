using System;

namespace MesaDePartesMPT
{
    static class Entrada
    {
        public static string LeerTexto()
        {
            string texto = Console.ReadLine() ?? "";
            return texto.Trim();
        }

        public static string PedirTextoObligatorio(string mensaje)
        {
            string resultado;
            bool valido;
            do
            {
                Console.WriteLine(mensaje);
                resultado = LeerTexto();
                valido = !string.IsNullOrWhiteSpace(resultado);

                if (!valido)
                {
                    Console.WriteLine("Error: este campo es obligatorio.");
                    Console.WriteLine("Por favor, ingrese un dato.");
                }
                else if (resultado.Contains('|'))
                {
                    Console.WriteLine("Error: no se permite el caracter |.");
                    valido = false;
                }
            } while (!valido);

            return resultado;
        }

        public static string PedirFecha()
        {
            string resultado;
            bool valida;
            do
            {
                Console.WriteLine("Fecha de recepcion (DD/MM/AAAA):");
                resultado = LeerTexto();
                valida = Validaciones.ValidarFecha(resultado);

                if (!valida)
                {
                    Console.WriteLine("Error: fecha invalida. Use el formato DD/MM/AAAA.");
                }
            } while (!valida);

            return resultado;
        }

        public static string PedirTipoTramite(string[] tiposTramite)
        {
            int opcn;
            bool esNumero;
            do
            {
                for (int i = 0; i < 4; i++)
                {
                    Console.WriteLine((i + 1) + ". " + tiposTramite[i]);
                }

                Console.WriteLine("Elija el tipo de tramite (1-4):");
                string input = LeerTexto();
                esNumero = int.TryParse(input, out opcn);

                if (!esNumero || opcn < 1 || opcn > 4)
                {
                    Console.WriteLine("Error: opcion invalida. Elija un numero del 1 al 4.");
                }
            } while (!esNumero || opcn < 1 || opcn > 4);

            return tiposTramite[opcn - 1];
        }

        public static string PedirEstado(string[] listaEstados)
        {
            int opcn;
            bool esNumero;
            do
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine((i + 1) + ". " + listaEstados[i]);
                }

                Console.WriteLine("Elija el nuevo estado (1-3):");
                string input = LeerTexto();
                esNumero = int.TryParse(input, out opcn);

                if (!esNumero || opcn < 1 || opcn > 3)
                {
                    Console.WriteLine("Error: opcion invalida. Elija un numero del 1 al 3.");
                }
            } while (!esNumero || opcn < 1 || opcn > 3);

            return listaEstados[opcn - 1];
        }

        public static bool Confirmar(string pregunta)
        {
            string respuesta;
            do
            {
                Console.WriteLine(pregunta + " (S/N):");
                respuesta = LeerTexto().ToUpper();

                if (respuesta != "S" && respuesta != "N")
                {
                    Console.WriteLine("Error: responda S o N.");
                }
            } while (respuesta != "S" && respuesta != "N");

            return respuesta == "S";
        }
    }
}
