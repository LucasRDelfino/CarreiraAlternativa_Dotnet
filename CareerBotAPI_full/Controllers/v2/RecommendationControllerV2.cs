using Microsoft.AspNetCore.Mvc;
using CareerBotAPI_full.Services;
using CareerBotAPI_full.Data;

namespace CareerBotAPI_full.Controllers.v2
{
    [ApiController]
    [Route("api/v2/recommendations")]
    public class RecommendationControllerV2 : ControllerBase
    {
        private readonly CareerRecommendationService _service;
         private readonly AppDbContext _db;

        public RecommendationControllerV2(CareerRecommendationService service,AppDbContext db)
        {
            _service = service;
            _db = db;

        }

        [HttpGet("{profileId}")]
        public async Task<IActionResult> GetRecommendations(int profileId)
        {
            var profile = await _db.UserProfiles.FindAsync(profileId);
            if (profile == null)
                return NotFound("Profile não encontrado.");

            var recs = _service.GenerateFor(profile);
            return Ok(recs);
        }
            }
        }

