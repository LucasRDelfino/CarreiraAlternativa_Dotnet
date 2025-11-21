namespace CareerBotAPI_full.Models
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Interesses { get; set; }
        public string Experiencia { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;
    }
}
