using AsistenteOpenAi.Interfaces;
using AsistenteOpenAi.Models;
using OpenAI.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace AsistenteOpenAi.Services
{
    public class OpenAIService : IAsistenteIA
    {
#pragma warning disable OPENAI001
        private readonly ResponsesClient cliente;
        private readonly string modelo;

        public OpenAIService(string modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo))
                throw new ArgumentException("El nombre del modelo no puede estar vacío.", nameof(modelo));

            this.cliente = new ResponsesClient("TU CLAVE SECRETA API");
            this.modelo = modelo;
        }

        public async Task<RespuestaIA> PreguntarAsync(PreguntaIA pregunta)
        {
            if (pregunta == null)
                throw new ArgumentNullException(nameof(pregunta), "La pregunta no puede ser nula.");

            using (var db = new ChatContext())
            {
                // 1. Buscar si ya existe la pregunta
                var existente = db.Conversaciones
                                  .FirstOrDefault(c => c.Pregunta == pregunta.Texto
                                                    && c.Asignatura == pregunta.Asignatura
                                                    && c.Estudiante == pregunta.Estudiante);

                if (existente != null)
                {
                    // Devolver la respuesta guardada
                    return new RespuestaIA(existente.Respuesta, modelo);
                }

                // 2. Si no existe, llamar a OpenAI
                string instrucciones = $"Eres un asistente de IA que ayuda a los estudiantes con sus preguntas sobre {pregunta.Asignatura}. " +
                                       $"El estudiante se llama {pregunta.Estudiante}. Responde de manera clara y concisa. " +
                                       $"Pregunta del estudiante: {pregunta.Texto}";

                ResponseResult resultado = await cliente.CreateResponseAsync(modelo, instrucciones);
                string textoRespuesta = resultado.GetOutputText();

                // 3. Guardar en la BD
                var nueva = new Conversacion
                {
                    Estudiante = pregunta.Estudiante,
                    Asignatura = pregunta.Asignatura,
                    Pregunta = pregunta.Texto,
                    Respuesta = textoRespuesta,
                    Fecha = DateTime.Now
                };

                db.Conversaciones.Add(nueva);
                db.SaveChanges();

                return new RespuestaIA(textoRespuesta, modelo);
            }
        }
    }
}