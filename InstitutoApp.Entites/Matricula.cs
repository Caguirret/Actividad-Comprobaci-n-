using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InstitutoApp.Entities
{
    [Table(name: "tbMatricula")]
    public class Matricula
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int EstudianteId { get; set; }

        [Required]
        public int CursoId { get; set; }

        public DateTime FechaMatricula { get; set; }

        [Column(name: "estado")]
        public bool Estado { get; set; }

        // Navegación entre las capas 
        [ForeignKey(nameof(EstudianteId))]
        public Estudiante? Estudiante { get; set; }

        [ForeignKey(nameof(CursoId))]
        public Curso? Curso { get; set; }
    }
}

