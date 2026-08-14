using System;
using System.Collections.Generic;
using System.Text;

namespace AsistenteOpenAi.Models
{
    public class PreguntaIA
    {
    
        public string Estudiante { get; set; }
        public string Asignatura { get; set; } 
        public string Texto { get; set; }
        public PreguntaIA(string estudiante, string asignatura, string texto)
        {

            if (string.IsNullOrWhiteSpace(estudiante))
            {
                throw new ArgumentException("El nombre del estudiante no puede estar vacío.", nameof(estudiante));
            }
            if (string.IsNullOrWhiteSpace(asignatura))
            {
                throw new ArgumentException("El nombre de la asignatura no puede estar vacío.", nameof(asignatura));
            }
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new ArgumentException("El texto de la pregunta no puede estar vacío.", nameof(texto));
            }

            Estudiante = estudiante;
            Asignatura = asignatura;
            Texto = texto;
        }


    }
}
