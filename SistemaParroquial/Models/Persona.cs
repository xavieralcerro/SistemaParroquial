using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParroquial.Models
{
    [Table("personas")]
    public class Persona
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        [Column("dni")]
        public required string DNI { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nombres")]
        public required string Nombres { get; set; }

        [Required]
        [StringLength(100)]
        [Column("apellidos")]
        public required string Apellidos { get; set; }

        [Required]
        [Column("fecha_nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [StringLength(15)]
        [Column("telefono")]
        public required string Telefono { get; set; }

        [StringLength(200)]
        [Column("direccion")]
        public required string Direccion { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}