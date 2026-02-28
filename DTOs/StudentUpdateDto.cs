using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.DTOs
{
    public class StudentUpdateDto
    {
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [Required]
        [StringLength(100)]
        public required string Surname { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Debes seleccionar al menos una materia.")]
        [MaxLength(3, ErrorMessage = "No puedes seleccionar más de 3 materias (Regla 5).")]
        public List<int> SubjectIds { get; set; } = [];
    }
}