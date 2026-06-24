using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InstitutoApp.DTOs.Estudiante
{
    public class EstudianteCreateDTO
    {

        [Required(ErrorMessage = "La cedula es obligatoria")]
        [StringLength(20, ErrorMessage = "Lo siento, Pero la Cedula no puede superar los 20 digitos")]
        public string Cedula { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        [StringLength(50)]
        public string PrimerApellido { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SegundoApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electronico es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo electronico no tiene un formato que sea valido")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 digitos, Por favor cambielo")]
        public string CorreoElectronico { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "El telefono no puede superar los 20 digitos ")]
        public string? Telefono { get; set; }
    }
}
