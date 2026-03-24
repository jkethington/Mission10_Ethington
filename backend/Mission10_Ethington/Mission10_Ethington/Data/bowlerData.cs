using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission10_Ethington.Data
{
    // Map to the existing "Bowlers" table in the SQLite database
    [Table("Bowlers")]
    public class bowlerData
    {
        [Key]
        public int BowlerID { get; set; }

        public string BowlerFirstName { get; set; } = string.Empty;
        public string BowlerLastName { get; set; } = string.Empty;
        public string? BowlerMiddleInit { get; set; }

        public string BowlerAddress { get; set; } = string.Empty;
        public string BowlerCity { get; set; } = string.Empty;
        public string BowlerState { get; set; } = string.Empty;
        public string BowlerZip { get; set; } = string.Empty;
        public string BowlerPhoneNumber { get; set; } = string.Empty;

        public int TeamID { get; set; }

        // Navigation property to the bowler's team
        public Team? Team { get; set; }
    }
}
