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
        public Task<RespuestaIA> PreguntarAsync(PreguntaIA pregunta)
        {
            throw new NotImplementedException();
        }
    }
}
