using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.Models
{
    public class Professor
    {

        public int Id { get; set; }
        public required string Name { get; set; }

        public List<Subject> Subjects { get; set; } = [];
    }
}