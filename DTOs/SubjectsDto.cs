using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.DTOs
{
    public class SubjectsDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int Credits { get; set; }

    }
}