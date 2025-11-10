namespace KasaHubBackend.Models
{
    public class User
    {
        public int Id { get; set; }                // Auto-increment ID
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string PreferredLanguage { get; set; } = string.Empty;
        public int Progress { get; set; } = 0;     // 0–100 percentage
    }
}
