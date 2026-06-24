using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InstitutoApp.DTOs.Matricula
{
    public class MatriculaResponseDTO
    {
        public int Id { get; set; }
        public DateTime FechaMatricula { get; set; }
        public bool Estado { get; set; }

        // Info del estudiante
        public int EstudianteId { get; set; }
        public string NombreEstudiante { get; set; }
        public string CedulaEstudiante { get; set; }

        // Info del curso
        public int CursoId { get; set; }
        public string NombreCurso { get; set; }
    }
}
