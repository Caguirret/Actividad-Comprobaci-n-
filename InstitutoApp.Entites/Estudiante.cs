using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace InstitutoApp.Entities
{
    [Table(name: "tbEstudiante")]
    public class Estudiante

        //Atributos de un estudiantes dentro del sistema que unas respectivas validaciones para cada tipo de dato
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //Id autogenerado dentro del sistema que evita DataDuplication
        public int Id { get; set; }

        [Required(ErrorMessage = "La cedula es obligatoria")]
        [StringLength(20, ErrorMessage = "Lo siento, Pero la Cedula no puede superar los 20 digitos")]
        public string Cedula { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre no puede ser menor a 3 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "EL primer apellido no puede superar los 50 digitos")]
        public string PrimerApellido { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "El segundo apellido no puede superar los 50 digitos")]
        public string? SegundoApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electronico es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo electronico no tiene un formato que sea valido")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 digitos, Por favor cambielo")]
        public string CorreoElectronico {  get; set; } = string.Empty;

        [StringLength(20,ErrorMessage = "El telefono no puede superar los 20 digitos ")]
        public string? Telefono {  get; set; }

        [Column(name: "estado")]
        public bool Estado {  get; set; }

        public DateTime FechaCreacion { get; set; }

        //Relacion entre el estudiante y si tiene muchas matriculas 
        public ICollection<Matricula>? Matriculas {  get; set; }
    }
}
