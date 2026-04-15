using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace UNACHsistemaescolar2.Models
{
    public partial class BDEscolarModel : DbContext
    {
        public BDEscolarModel()
            : base("name=BDEscolarEntityModel")
        {
        }

        public virtual DbSet<Alumno> Alumnos { get; set; }
        public virtual DbSet<Profesore> Profesores { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Alumno>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Alumno>()
                .Property(e => e.Direccion)
                .IsUnicode(false);

            modelBuilder.Entity<Alumno>()
                .Property(e => e.Telefono)
                .IsUnicode(false);

            modelBuilder.Entity<Alumno>()
                .Property(e => e.correo)
                .IsUnicode(false);

            modelBuilder.Entity<Profesore>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Profesore>()
                .Property(e => e.RFC)
                .IsUnicode(false);

            modelBuilder.Entity<Profesore>()
                .Property(e => e.Perfil)
                .IsUnicode(false);

            modelBuilder.Entity<Profesore>()
                .Property(e => e.correo)
                .IsUnicode(false);

            modelBuilder.Entity<Profesore>()
                .Property(e => e.Telefono)
                .IsUnicode(false);
        }
    }
}
