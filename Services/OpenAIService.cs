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

            this.cliente = new ResponsesClient("TU CLAVE DE API");
            this.modelo = modelo;
        }

        public async Task<RespuestaIA> PreguntarAsync(PreguntaIA pregunta)
        {
            if (pregunta == null)
                throw new ArgumentNullException(nameof(pregunta), "La pregunta no puede ser nula.");

            using (var db = new ChatContext())
            {
                // Buscar si ya existe la pregunta (independiente de quién la hizo)
                var existente = db.Conversaciones
                                  .FirstOrDefault(c => c.Pregunta == pregunta.Texto);

                if (existente != null)
                {
                    // Mensaje personalizado con saludo y respuesta guardada
                    string textoRespuesta = $"Atencion: La pregunta ya existe en la base de datos.\n\n" +
                                            $"Respuesta previa:\n" +
                                            $"Hola {pregunta.Estudiante}, {existente.Respuesta}\n\n" +
                                            $"Modelo utilizado: {modelo}\n" +
                                            $"Fecha guardada: {existente.Fecha}";

                    return new RespuestaIA(textoRespuesta, modelo);
                }

                // Si no existe, llamar a OpenAI
                string instrucciones = $"Eres un asistente de IA que ayuda a los estudiantes con sus preguntas sobre {pregunta.Asignatura}. " +
                                       $"El estudiante se llama {pregunta.Estudiante}. Responde de manera clara y concisa. " +
                                       $"Pregunta del estudiante: {pregunta.Texto}";

                ResponseResult resultado = await cliente.CreateResponseAsync(modelo, instrucciones);
                string textoRespuestaGenerada = resultado.GetOutputText();

                // Guardar en la BD
                var nueva = new Conversacion
                {
                    Estudiante = pregunta.Estudiante,
                    Asignatura = pregunta.Asignatura,
                    Pregunta = pregunta.Texto,
                    Respuesta = textoRespuestaGenerada,
                    Fecha = DateTime.Now
                };

                db.Conversaciones.Add(nueva);
                db.SaveChanges();

                return new RespuestaIA(textoRespuestaGenerada, modelo);
            }
        }
    }
}