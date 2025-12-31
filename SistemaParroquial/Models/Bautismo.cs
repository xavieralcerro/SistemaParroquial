using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParroquial.Models
{
    [Table("bautismos")]
    public class Bautismo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("persona_id")]
        public int PersonaId { get; set; }

        [ForeignKey("PersonaId")]
        public required Persona Persona { get; set; }

        [Required]
        [Column("fecha")]
        public DateTime Fecha { get; set; }

        [StringLength(100)]
        [Column("padrino")]
        public required string Padrino { get; set; }

        [StringLength(100)]
        [Column("madrina")]
        public required string Madrina { get; set; }

        [Column("libro")]
        public int? Libro { get; set; }

        [Column("folio")]
        public int? Folio { get; set; }

        [Column("acta")]
        public int? Acta { get; set; }

        [StringLength(200)]
        [Column("lugar")]
        public required string Lugar { get; set; }

        [StringLength(150)]
        [Column("ministro")]
        public required string Ministro { get; set; }

        [Column("observaciones")]
        public required string Observaciones { get; set; }
    }
}
