using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.DTOs
{
    public class StudentResponseDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public List<SubjectsDto> Subjects { get; set; } = [];
    }
}