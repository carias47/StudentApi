using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.DTOs
{
    public class ClassmateGroupDto
    {
        public int SubjectId { get; set; }
        public required string SubjectName { get; set; }
        public List<string> ClassmateNames { get; set; } = new List<string>();
    }
}