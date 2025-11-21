using CareerBotAPI_full.Data;
using CareerBotAPI_full.Models;
using Microsoft.AspNetCore.Mvc;

namespace CareerBotAPI.Controllers.v1
{
    [ApiController]
    [Route("api/v1/recommendations")]
    public class RecommendationControllerV1 : ControllerBase
    {
        [HttpGet("{profileId}")]
        public IActionResult GetRecommendations(int profileId)
        {
            var recs = new List<object>
            {
                new { Carreira = "Analista de Dados", MiniAcao = "Fazer projeto no Kaggle hoje à noite."},
                new { Carreira = "Desenvolvedora Web", MiniAcao = "Criar landing page simples em 2h."},
                new { Carreira = "Social Media Tech", MiniAcao = "Criar um post tecnológico no fim de semana."}
            };

            return Ok(recs);
        }
    }
}
