using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTOs
{
    public class StudentCreateDto
    {
        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [Required]
        [StringLength(100)]
        public required string Surname { get; set; }

        [Required]
        [MaxLength(3, ErrorMessage = "No puedes seleccionar más de 3 materias.")]
        public List<int> SubjectIds { get; set; } = [];
    }
}
