namespace MesaDePartesMPT
{
    class Expediente
    {
        public string Codigo { get; set; }
        public string Solicitante { get; set; }
        public string Tipo { get; set; }
        public string Asunto { get; set; }
        public string Fecha { get; set; }
        public string Estado { get; set; }

        public Expediente(string codigo, string solicitante, string tipo, string asunto, string fecha, string estado)
        {
            Codigo = codigo;
            Solicitante = solicitante;
            Tipo = tipo;
            Asunto = asunto;
            Fecha = fecha;
            Estado = estado;
        }
    }
}
