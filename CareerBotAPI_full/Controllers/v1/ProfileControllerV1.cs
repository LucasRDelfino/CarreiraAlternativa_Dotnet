using CareerBotAPI_full.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CareerBotAPI_full.Models;

namespace CareerBotAPI.Controllers.v1
{
    [ApiController]
    [Route("api/v1/profile")]
    public class ProfileControllerV1 : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProfileControllerV1(AppDbContext db)
        {
            _db = db;
        }

        // -----------------------------------------
        // CREATE (POST)
        // -----------------------------------------
        /// <summary>
        /// Cria um novo perfil de usuário.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(UserProfile))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserProfile>> Create([FromBody] UserProfile profile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _db.UserProfiles.Add(profile);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = profile.Id }, profile);
        }

        // -----------------------------------------
        // READ (GET BY ID)
        // -----------------------------------------
        /// <summary>
        /// Busca um perfil pelo ID.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserProfile), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfile>> GetById(int id)
        {
            var profile = await _db.UserProfiles.FindAsync(id);

            if (profile == null)
                return NotFound(new { message = "Perfil não encontrado." });

            return Ok(profile);
        }

        // -----------------------------------------
        // UPDATE (PUT)
        // -----------------------------------------
        /// <summary>
        /// Atualiza as informações de um perfil existente.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UserProfile), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfile>> Update(
            int id,
            [FromBody] UserProfile updatedProfile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _db.UserProfiles.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Perfil não encontrado." });

            // Atualização segura
            existing.Nome = updatedProfile.Nome ?? existing.Nome;
            existing.Interesses = updatedProfile.Interesses ?? existing.Interesses;
            existing.Experiencia = updatedProfile.Experiencia ?? existing.Experiencia;

            await _db.SaveChangesAsync();
            return Ok(existing);
        }

        // -----------------------------------------
        // DELETE
        // -----------------------------------------
        /// <summary>
        /// Exclui um perfil pelo ID.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var profile = await _db.UserProfiles.FindAsync(id);
            if (profile == null)
                return NotFound(new { message = "Perfil não encontrado." });

            _db.UserProfiles.Remove(profile);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
