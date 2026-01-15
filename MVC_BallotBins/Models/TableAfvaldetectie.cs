using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BallotBinMVC.Models
{
    [Table("table_afvaldetectie")]
    public class TableAfvaldetectie
    {
        [Column("id")]
        public string id { get; set; } = string.Empty;

        [Column("naam")]
        public string naam { get; set; } = string.Empty;

        [Column("tijd")]
        public DateTime tijd { get; set; }

        [Column("stelling")]
        public string stelling { get; set; } = string.Empty;

        [Column("antwoord_A")]
        public string antwoord_A { get; set; } = string.Empty;

        [Column("antwoord_B")]
        public string antwoord_B { get; set; } = string.Empty;

        [Column("stemmen_voor")]
        public int stemmen_voor { get; set; }

        [Column("stemmen_tegen")]
        public int stemmen_tegen { get; set; }

        [Column("afval_teller")]
        public int afvalteller { get; set; }

        [Column("capaciteit")]
        public int capaciteit { get; set; }

        [Column("prullenbak_status")]
        public string prullenbak_status { get; set; } = string.Empty;

        [Column("kaart")]
        public string kaart { get; set; } = string.Empty;
    }
}