namespace KasaHubBackend.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        // 🔗 Foreign Key to Language
        public int LanguageId { get; set; }
        public Language? Language { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public string? AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }

        public string? QuizQuestion { get; set; }
        public string? QuizAnswer { get; set; }

        public string Level { get; set; } = "Beginner";
        public string? TranslationHint { get; set; }
    }
}
