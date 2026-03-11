using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission10_JeremyRichards.Data
{
    // one per row in Bowlers table, names match DB
    public class Bowler
    {
        [Key]
        public int BowlerID { get; set; }
        public string BowlerLastName { get; set; } = string.Empty;
        public string BowlerFirstName { get; set; } = string.Empty;
        public string? BowlerMiddleInit { get; set; }
        public string? BowlerAddress { get; set; }
        public string? BowlerCity { get; set; }
        public string? BowlerState { get; set; }
        public string? BowlerZip { get; set; }
        public string? BowlerPhoneNumber { get; set; }
        public int TeamID { get; set; }

        // team row loaded when bowler is loaded (for team name)
        [ForeignKey("TeamID")]
        public Team? Team { get; set; }
    }
}
