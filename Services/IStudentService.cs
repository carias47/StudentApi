using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentApi.DTOs;

namespace StudentApi.Services
{
    public interface IStudentService
    {
        /// Obtiene una lista paginada de estudiantes.
        Task<PagedResultDto> GetAllAsync(int pageNumber, int pageSize, string? query);

        // Obtiene un estudiante por su identificador.
        Task<StudentResponseDto?> GetByIdAsync(int id);

        /// Crea un nuevo estudiante.
        Task<StudentResponseDto> CreateAsync(StudentCreateDto dto);

        /// Actualiza un estudiante existente.
        Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto);

        /// Elimina un estudiante por su identificador.
        Task<bool> DeleteAsync(int id);

        /// Obtiene los compañeros de clase de un estudiante agrupados por materia.
        Task<IEnumerable<ClassmateGroupDto>> GetClassmatesAsync(int studentId);
    }
}