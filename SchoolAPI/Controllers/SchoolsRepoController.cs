using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsRepoController : ControllerBase
    {
        private readonly ISchoolRepository _repository;
        private readonly IMapper _mapper;

        public SchoolsRepoController(ISchoolRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet("get-all-schools")]
        public async Task<ActionResult<IEnumerable<SchoolDTO>>> GetSchools()
        {
            var schools = await _repository.GetAllAsync();
            // Convert the List<School> into List<SchoolDTO>
            var schoolsDto = _mapper.Map<IEnumerable<SchoolDTO>>(schools);
            return Ok(schoolsDto);
        }

        [HttpGet("get-school-by-id/{id}")]
        public async Task<ActionResult<SchoolDTO>> GetSchool(int id)
        {
            var school = await _repository.GetByIdAsync(id);
            if (school == null) return NotFound();

            var schoolDto = _mapper.Map<SchoolDTO>(school);
            return Ok(schoolDto);
        }
        // POST: api/SchoolsRepo/create-school
        [HttpPost("create-school")]
        public async Task<ActionResult<SchoolDTO>> PostSchool(SchoolDTO schoolDto)
        {
            // 1. Map DTO -> Entity (Database model)
            var school = _mapper.Map<School>(schoolDto);

            // Set ID to 0 for auto-increment
            school.Id = 0;

            await _repository.AddAsync(school);

            // 2. Map Entity back to DTO for the response
            var createdSchoolDto = _mapper.Map<SchoolDTO>(school);

            return CreatedAtAction("GetSchool", new { id = createdSchoolDto.Id }, createdSchoolDto);
        }

        // PUT: api/SchoolsRepo/edit-school/5
        [HttpPut("edit-school/{id}")]
        public async Task<IActionResult> PutSchool(int id, SchoolDTO schoolDto)
        {
            if (id != schoolDto.Id) return BadRequest();

            // Map DTO -> Entity
            var school = _mapper.Map<School>(schoolDto);

            await _repository.UpdateAsync(school);
            return NoContent();
        }

        // DELETE: api/SchoolsRepo/delete-school/5
        [HttpDelete("delete-school/{id}")]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            if (!await _repository.ExistsAsync(id)) return NotFound();

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}