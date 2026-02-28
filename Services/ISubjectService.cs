using StudentApi.DTOs;

namespace StudentApi.Services
{
    public interface ISubjectService
    {
        /// <summary>Obtiene la lista completa de materias disponibles.</summary>
        Task<IEnumerable<SubjectsDto>> GetAllSubjectsAsync();
    }
}
