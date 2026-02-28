using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Credits { get; set; } = 3;

        public int ProfessorId { get; set; }
        public required Professor Professor { get; set; }

        public List<StudentSubject> StudentSubjects { get; set; } = [];
    }
}