namespace KasaHubBackend.Models
{
    public class Language
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty; // e.g., "twi", "ewe", "ga", "dagbani"
        public string Name { get; set; } = string.Empty; // e.g., "Twi", "Ewe", "Ga", "Dagbani"

        // Relationship — one language can have many lessons
        public ICollection<Lesson>? Lessons { get; set; }
    }
}
