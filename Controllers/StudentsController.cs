using Microsoft.AspNetCore.Mvc;
using StudentApi.DTOs;
using StudentApi.Services;

namespace StudentApi.Controllers
{
    /// <summary>
    /// Gestión de estudiantes: consulta, registro, actualización y baja.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service) => _service = service;

        /// <summary>
        /// Obtiene una lista paginada de estudiantes con soporte de búsqueda por nombre o apellido.
        /// </summary>
        /// <param name="pageNumber">Número de página (por defecto: 1).</param>
        /// <param name="pageSize">Cantidad de resultados por página (por defecto: 10).</param>
        /// <param name="query">Texto de búsqueda opcional por nombre o apellido.</param>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto>> GetAll(int pageNumber = 1, int pageSize = 10, string? query = null)
        {
            var response = await _service.GetAllAsync(pageNumber, pageSize, query);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene el detalle de un estudiante por su identificador único.
        /// </summary>
        /// <param name="id">ID del estudiante.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            return student == null ? NotFound() : Ok(student);
        }

        /// <summary>
        /// Obtiene los compañeros de clase de un estudiante agrupados por materia.
        /// </summary>
        /// <param name="id">ID del estudiante.</param>
        [HttpGet("{id}/classmates")]
        [ProducesResponseType(typeof(IEnumerable<ClassmateGroupDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<ClassmateGroupDto>>> GetClassmates(int id)
        {
            return Ok(await _service.GetClassmatesAsync(id));
        }

        /// <summary>
        /// Registra un nuevo estudiante con exactamente 3 materias de distintos profesores.
        /// </summary>
        /// <param name="dto">Datos del nuevo estudiante.</param>
        [HttpPost]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<StudentResponseDto>> Create(StudentCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Actualiza los datos y la carga académica de un estudiante existente.
        /// </summary>
        /// <param name="id">ID del estudiante a actualizar.</param>
        /// <param name="dto">Nuevos datos del estudiante.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<StudentResponseDto>> Update(int id, StudentUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Elimina un estudiante y su carga académica asociada.
        /// </summary>
        /// <param name="id">ID del estudiante a eliminar.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
