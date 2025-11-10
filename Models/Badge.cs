namespace KasaHubBackend.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // e.g. “Language Starter”
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public int RequiredLessons { get; set; } // Number of lessons to earn this badge
    }
}
