using Microsoft.AspNetCore.Mvc;
using KasaHubBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace KasaHubBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LanguagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LanguagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("by-language/{code}")]
        public async Task<IActionResult> GetLessonsByLanguage(string code, [FromQuery] bool includeTranslation = false)
        {
            var lessons = await _context.Lessons
                .Include(l => l.Language)
                .Where(l => l.Language.Code.ToLower() == code.ToLower())
                .ToListAsync();

            if (!lessons.Any())
                return NotFound($"No lessons found for {code}");

            if (!includeTranslation)
            {
                lessons.ForEach(l => l.TranslationHint = null);
            }

            return Ok(lessons);
        }
    }
}
