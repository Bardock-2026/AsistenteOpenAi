using System;
using System.Collections.Generic;
using System.Text;

namespace AsistenteOpenAi.Models
{
    public class RespuestaIA
    {
        

        public string Texto {  get; set; }
        public string ModuloUtilizado { get; set; }

        public DateTime Fecha { get; set; }

        public RespuestaIA(string texto, string moduloUtilizado, DateTime fecha)
        {
            Texto = texto;
            ModuloUtilizado = moduloUtilizado;
            Fecha = fecha;
        }
    }
}
