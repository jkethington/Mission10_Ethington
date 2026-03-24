using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission10_Ethington.Data
{
    // Map to the existing "Teams" table in the SQLite database
    [Table("Teams")]
    public class Team
    {
        [Key]
        public int TeamID { get; set; }

        public string TeamName { get; set; } = string.Empty;
    }
}

