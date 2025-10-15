namespace serveur15.Models.DTOs
{
    public class DinosaurDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Specie { get; set; } = null!;
        public virtual List<int> IncidentsId { get; set; } = new List<int>();
        public virtual int ZookeeperId { get; set; }
    }
}
