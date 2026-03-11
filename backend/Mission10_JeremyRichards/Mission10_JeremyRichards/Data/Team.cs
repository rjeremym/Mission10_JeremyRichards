using System.ComponentModel.DataAnnotations;

namespace Mission10_JeremyRichards.Data
{
    // one per row in Teams table
    public class Team
    {
        [Key]
        public int TeamID { get; set; }
        public string TeamName { get; set; } = string.Empty;
    }
}
