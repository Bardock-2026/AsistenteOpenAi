using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AsistenteOpenAi.Models
{
    public class Conversacion
    {
        public int Id { get; set; }
        public string Estudiante { get; set; }
        public string Asignatura { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class ChatContext : DbContext
    {
        public DbSet<Conversacion> Conversaciones { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-DQDC13N\\SQLEXPRESS;Database=OPENAI_FCALDERON;Trusted_Connection=True;TrustServerCertificate=True;",
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,                          // número de reintentos
                    maxRetryDelay: TimeSpan.FromSeconds(10),   // tiempo máximo entre reintentos
                    errorNumbersToAdd: null                    // puedes especificar errores adicionales si quieres
                )
            );
        }
    }
}
