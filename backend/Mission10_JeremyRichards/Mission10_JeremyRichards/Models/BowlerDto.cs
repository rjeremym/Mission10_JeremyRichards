namespace Mission10_JeremyRichards.Models
{
    // sent to React (flat, camelCase in JSON)
    public class BowlerDto
    {
        public int BowlerId { get; set; }
        public string BowlerName { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
