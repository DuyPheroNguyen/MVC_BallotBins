using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_BallotBins.Models
{
    [Table("table_users", Schema = "dbo")]
    public class TableUser
    {
        [Key]
        [Column("id", TypeName = "nchar(10)")]
        public string Id { get; set; } = string.Empty;

        [Column("username", TypeName = "varchar(100)")]
        public string Username { get; set; } = string.Empty;

        [Column("role", TypeName = "varchar(50)")]
        public string Role { get; set; } = string.Empty;

        [Column("password", TypeName = "varchar(100)")]
        public string Password { get; set; } = string.Empty;
    }
}
