namespace UNACHsistemaescolar2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Profesore
    {
        public int id { get; set; }

        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(13)]
        public string RFC { get; set; }

        [StringLength(200)]
        public string Perfil { get; set; }

        [StringLength(100)]
        public string correo { get; set; }

        [StringLength(50)]
        public string Telefono { get; set; }

        [Column(TypeName = "date")]
        public DateTime FechaNacimiento { get; set; }

        public DateTime FechaCreaccion { get; set; }

        public bool Activo { get; set; }
    }
}
