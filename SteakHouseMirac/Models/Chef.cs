namespace SteakHouseMirac.Models
{
    public class Chef
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ImagePath { get; set; }

        public int PositionId { get; set; }
        public Position? Position { get; set; }

    }
}
