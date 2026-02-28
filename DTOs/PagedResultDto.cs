using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.DTOs
{
    public class PagedResultDto
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? query { get; set; }
        public IEnumerable<StudentResponseDto> Students { get; set; } = new List<StudentResponseDto>();
    }
}