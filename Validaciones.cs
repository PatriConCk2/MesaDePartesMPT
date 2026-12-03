namespace MesaDePartesMPT
{
    static class Validaciones
    {
        public static bool ValidarFecha(string fecha)
        {
            if (fecha.Length != 10)
            {
                return false;
            }

            if (fecha.Substring(2, 1) != "/" || fecha.Substring(5, 1) != "/")
            {
                return false;
            }

            for (int i = 0; i < 10; i++)
            {
                if (i != 2 && i != 5)
                {
                    if (!char.IsDigit(fecha[i]))
                    {
                        return false;
                    }
                }
            }

            int dia = int.Parse(fecha.Substring(0, 2));
            int mes = int.Parse(fecha.Substring(3, 2));
            int anio = int.Parse(fecha.Substring(6, 4));

            if (anio < 1900 || anio > 2100 || mes < 1 || mes > 12)
            {
                return false;
            }

            int diasMes;
            switch (mes)
            {
                case 2:
                    diasMes = EsBisiesto(anio) ? 29 : 28;
                    break;
                case 4: case 6: case 9: case 11:
                    diasMes = 30;
                    break;
                default:
                    diasMes = 31;
                    break;
            }

            if (dia < 1 || dia > diasMes)
            {
                return false;
            }

            return true;
        }

        public static bool EsBisiesto(int year)
        {
            if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
            {
                return true;
            }
            return false;
        }

        public static bool ValidarFormatoCodigo(string codigo)
        {
            if (codigo.Length != 7)
            {
                return false;
            }
            if (codigo.Substring(0, 4) != "EXP-")
            {
                return false;
            }

            for (int i = 4; i < 7; i++)
            {
                if (!char.IsDigit(codigo[i]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
