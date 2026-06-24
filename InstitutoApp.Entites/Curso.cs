using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InstitutoApp.Entities
{
    [Table(name: "tbCurso")]
    public class Curso
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del curso es obligatorio")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe estar entre 3 a 150 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripcion no puede superar los 500 digitos")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El cupo maximo es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "el cupo maximo debe ser mayor a 1")]
        public int CupoMaximo { get; set; }

        [Column(name: "estado")]
        public bool Estado { get; set; }

        public DateTime FechaCreacion { get; set; }

        //Relacion entre un curso y varias matriculas de estudiantes
        public ICollection<Matricula>? Matriculas { get; set; }

    }
}
