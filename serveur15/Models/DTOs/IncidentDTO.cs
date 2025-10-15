namespace serveur15.Models.DTOs
{
    public class IncidentDTO
    {
        public int Id { get; set; }
        public int NbCasualties { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = null!;

        public virtual List<int> DinosaursId { get; set; } = new List<int>();
    }
}
