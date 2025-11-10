using Microsoft.AspNetCore.Mvc;
using KasaHubBackend.Data;
using KasaHubBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace KasaHubBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProgressController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("complete-lesson")]
        public async Task<IActionResult> CompleteLesson([FromBody] UserProgress progress)
        {
            var existing = await _context.UserProgress
                .FirstOrDefaultAsync(p => p.UserName == progress.UserName && p.LessonId == progress.LessonId);

            if (existing != null)
            {
                existing.IsCompleted = true;
                existing.QuizScore = progress.QuizScore;
                existing.DateCompleted = DateTime.UtcNow;
                _context.UserProgress.Update(existing);
            }
            else
            {
                progress.IsCompleted = true;
                progress.DateCompleted = DateTime.UtcNow;
                _context.UserProgress.Add(progress);
            }

            await _context.SaveChangesAsync();

            // Award badge if user meets criteria
            var completedCount = await _context.UserProgress
                .CountAsync(p => p.UserName == progress.UserName && p.IsCompleted);

            var badge = await _context.Badges
                .OrderBy(b => b.RequiredLessons)
                .FirstOrDefaultAsync(b => completedCount >= b.RequiredLessons);

            if (badge != null)
                progress.BadgeEarned = badge.Title;

            await _context.SaveChangesAsync();

            return Ok(progress);
        }

        [HttpGet("summary/{userName}")]
        public async Task<IActionResult> GetSummary(string userName)
        {
            var progress = await _context.UserProgress
                .Where(p => p.UserName == userName)
                .ToListAsync();

            var completedLessons = progress.Count(p => p.IsCompleted);
            var avgScore = progress.Any() ? progress.Average(p => p.QuizScore) : 0;

            return Ok(new
            {
                User = userName,
                CompletedLessons = completedLessons,
                AverageScore = avgScore,
                LastActivity = progress.OrderByDescending(p => p.DateCompleted).FirstOrDefault()?.DateCompleted,
                WeeklyActivity = progress.GroupBy(p => p.DateCompleted.Date)
                                         .Select(g => new { Date = g.Key, Count = g.Count() })
                                         .TakeLast(7)
            });
        }
    }
}
