using Microsoft.AspNetCore.Mvc;
using StudentApi.DTOs;
using StudentApi.Services;

namespace StudentApi.Controllers
{
    /// <summary>
    /// Consulta de materias disponibles para la inscripción de estudiantes.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        /// <summary>
        /// Obtiene la lista completa de materias con su nombre y créditos.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SubjectsDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SubjectsDto>>> Get()
        {
            var subjects = await _subjectService.GetAllSubjectsAsync();
            return Ok(subjects);
        }
    }
}
