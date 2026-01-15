using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_BallotBins.Models
{
    [Table("table_afvaldetectie", Schema = "dbo")]
    public class TableAfvaldetectie
    {
        [Key]
        [Column("id", TypeName = "nchar(10)")]
        public string Id { get; set; } = string.Empty;

        [Column("naam", TypeName = "varchar(50)")]
        public string? Naam { get; set; }

        [Column("tijd", TypeName = "datetime")]
        public DateTime Tijd { get; set; }

        [Column("stelling", TypeName = "varchar(50)")]
        public string Stelling { get; set; } = string.Empty;

        [Column("antwoord_A", TypeName = "varchar(50)")]
        public string? AntwoordA { get; set; }

        [Column("antwoord_B", TypeName = "varchar(50)")]
        public string? AntwoordB { get; set; }

        [Column("stemmen_voor")]
        public int StemmenVoor { get; set; }

        [Column("stemmen_tegen")]
        public int StemmenTegen { get; set; }

        [Column("afval_teller")]
        public int AfvalTeller { get; set; }

        [Column("capaciteit")]
        public int Capaciteit { get; set; }

        [Column("prullenbak_status", TypeName = "varchar(50)")]
        public string? PrullenbakStatus { get; set; }

        [Column("kaart", TypeName = "varchar(max)")]
        public string Kaart { get; set; } = string.Empty;
    }
}
