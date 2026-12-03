namespace MesaDePartesMPT
{
    static class Busqueda
    {
        public static int BuscarPosicion(Expediente[] expedientes, int total, string codigoABuscar)
        {
            return BuscarRecursivo(expedientes, codigoABuscar, 0, total);
        }

        // Busqueda recursiva: revisa la posicion inicio y si no es, avanza con inicio + 1
        public static int BuscarRecursivo(Expediente[] expedientes, string codigo, int inicio, int total)
        {
            if (inicio >= total)
            {
                return -1;
            }

            if (expedientes[inicio].Codigo == codigo)
            {
                return inicio;
            }

            return BuscarRecursivo(expedientes, codigo, inicio + 1, total);
        }

        public static int BuscarTexto(string[] lista, string valor, int inicio)
        {
            if (inicio >= lista.Length)
            {
                return -1;
            }

            if (lista[inicio] == valor)
            {
                return inicio;
            }

            return BuscarTexto(lista, valor, inicio + 1);
        }
    }
}
