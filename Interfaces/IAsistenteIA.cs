using AsistenteOpenAi.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AsistenteOpenAi.Interfaces
{
    public interface IAsistenteIA
    {
       public Task<RespuestaIA> PreguntarAsync(PreguntaIA pregunta);


    }
}
