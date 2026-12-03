using System;

namespace MesaDePartesMPT
{
    static class Gestion
    {
        public static void MostrarExpediente(Expediente e, int pos)
        {
            Console.WriteLine("codigo: " + e.Codigo);
            Console.WriteLine("solicitante: " + e.Solicitante);
            Console.WriteLine("tipo: " + e.Tipo);
            Console.WriteLine("asunto: " + e.Asunto);
            Console.WriteLine("fecha: " + e.Fecha);
            Console.WriteLine("Estado: " + e.Estado);
            Console.WriteLine("Posicion: " + (pos + 1));
            Console.WriteLine("=================");
        }

        public static void Listar(Expediente[] expedientes, int total)
        {
            if (total == 0)
            {
                Console.WriteLine("La lista esta vacia");
            }
            else
            {
                for (int i = 0; i < total; i++)
                {
                    MostrarExpediente(expedientes[i], i);
                }
            }
        }

        public static void Registrar(ref Expediente[] expedientes, ref int total, string[] tiposTramite)
        {
            string codigo = Entrada.PedirTextoObligatorio("Codigo (ej. EXP-001):").ToUpper();

            if (!Validaciones.ValidarFormatoCodigo(codigo))
            {
                Console.WriteLine("ERROR: el codigo debe tener el formato EXP-001. No se registro.");
                return;
            }

            if (Busqueda.BuscarPosicion(expedientes, total, codigo) != -1)
            {
                Console.WriteLine("ERROR: el codigo ya existe. No se registro.");
                return;
            }

            string solicitante = Entrada.PedirTextoObligatorio("Solicitante (ficticio):");
            string tipo = Entrada.PedirTipoTramite(tiposTramite);
            string asunto = Entrada.PedirTextoObligatorio("Asunto:");
            string fecha = Entrada.PedirFecha();

            if (total >= expedientes.Length)
            {
                Array.Resize(ref expedientes, expedientes.Length * 2);
                Console.WriteLine("Capacidad ampliada a " + expedientes.Length + ".");
            }

            expedientes[total] = new Expediente(codigo, solicitante, tipo, asunto, fecha, "Recibido");
            total++;

            Console.WriteLine("Expediente " + codigo + " registrado correctamente.");
        }

        public static void BuscarExpediente(Expediente[] expedientes, int total)
        {
            string cod = Entrada.PedirTextoObligatorio("¿Cual es su codigo?").ToUpper();
            int pos = Busqueda.BuscarPosicion(expedientes, total, cod);

            if (pos == -1)
            {
                Console.WriteLine("No se encontro el codigo");
            }
            else
            {
                MostrarExpediente(expedientes[pos], pos);
            }
        }

        public static void Modificar(Expediente[] expedientes, string[] listaEstados, int total)
        {
            if (total == 0)
            {
                Console.WriteLine("No hay expedientes para modificar.");
                return;
            }

            string cod = Entrada.PedirTextoObligatorio("Codigo del expediente a modificar:").ToUpper();
            int pos = Busqueda.BuscarPosicion(expedientes, total, cod);

            if (pos == -1)
            {
                Console.WriteLine("No se encontro el codigo");
                return;
            }

            MostrarExpediente(expedientes[pos], pos);

            Console.WriteLine("1. Modificar estado");
            Console.WriteLine("2. Modificar asunto");
            Console.Write("Elija una opcion (1-2): ");
            string op = Entrada.LeerTexto();

            string nuevoValor;
            if (op == "1")
            {
                nuevoValor = Entrada.PedirEstado(listaEstados);
            }
            else if (op == "2")
            {
                nuevoValor = Entrada.PedirTextoObligatorio("Nuevo asunto:");
            }
            else
            {
                Console.WriteLine("Error: Opcion invalida.");
                return;
            }

            if (Entrada.Confirmar("¿Confirma el cambio?"))
            {
                if (op == "1")
                {
                    expedientes[pos].Estado = nuevoValor;
                }
                else
                {
                    expedientes[pos].Asunto = nuevoValor;
                }

                Archivos.Guardar(expedientes, total);
                Console.WriteLine("Expediente " + cod + " modificado correctamente.");
            }
            else
            {
                Console.WriteLine("Modificacion cancelada.");
            }
        }

        public static void Eliminar(Expediente[] expedientes, ref int total)
        {
            if (total == 0)
            {
                Console.WriteLine("No hay expedientes para eliminar.");
                return;
            }

            string cod = Entrada.PedirTextoObligatorio("Codigo del expediente a eliminar:").ToUpper();
            int pos = Busqueda.BuscarPosicion(expedientes, total, cod);

            if (pos == -1)
            {
                Console.WriteLine("No se encontro el codigo");
                return;
            }

            MostrarExpediente(expedientes[pos], pos);

            if (Entrada.Confirmar("¿Confirma eliminar el expediente " + cod + "?"))
            {
                for (int i = pos; i < total - 1; i++)
                {
                    expedientes[i] = expedientes[i + 1];
                }

                total--;
                expedientes[total] = null!;

                Archivos.Guardar(expedientes, total);
                Console.WriteLine("Expediente " + cod + " eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Eliminacion cancelada.");
            }
        }
    }
}
