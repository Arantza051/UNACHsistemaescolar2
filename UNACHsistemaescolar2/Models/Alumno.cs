namespace UNACHsistemaescolar2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Alumnos")]
    public partial class Alumno
    {
        public int id { get; set; }

        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(150)]
        public string Direccion { get; set; }

        [StringLength(10)]
        public string Telefono { get; set; }

        [StringLength(100)]
        public string correo { get; set; }

        [Column(TypeName = "date")]
        public DateTime? FechaNacimiento { get; set; }

        public DateTime FechaCreaccion { get; set; }

        public bool Activo { get; set; }
    }
}
