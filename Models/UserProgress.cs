using System;

namespace KasaHubBackend.Models
{
    public class UserProgress
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty; // from name input
        public int Age { get; set; }
        public string PreferredLanguage { get; set; } = string.Empty;

        public int LessonId { get; set; } // Foreign key reference to Lesson
        public bool IsCompleted { get; set; } = false;

        public int QuizScore { get; set; } = 0;

        public DateTime DateCompleted { get; set; } = DateTime.UtcNow;

        public string? BadgeEarned { get; set; } // e.g. “Starter”, “Explorer”
    }
}
