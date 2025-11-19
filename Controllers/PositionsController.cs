using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PDF_REPORT.DTOs;
using PDF_REPORT.Entities;
using PDF_REPORT.Interfaces;

namespace PDF_REPORT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionsController : ControllerBase
    { private readonly IGenericRepository<Position> _positionRepo;
        public PositionsController(IGenericRepository<Position> positionRepo)
        {
            _positionRepo = positionRepo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPositions()
        {
            var positions = await _positionRepo.GetAllAsync();
            return Ok(positions);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetPositionById(int id)
        {
            var position = await _positionRepo.GetByIdAsync(id);
            if (position == null)
                return NotFound();
            return Ok(position);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePosition([FromBody] CreatePositionDto dto)
        {
            var position = new Position
            {
                Name = dto.Name,
                DeptID = dto.DeptID
            };
            await _positionRepo.AddAsync(position);
            return CreatedAtAction(nameof(GetPositionById), new { id = position.Id }, position);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdatePosition(int id, [FromBody] CreatePositionDto dto)
        {
            var position = await _positionRepo.GetByIdAsync(id);
            if (position == null)
                return NotFound();
            position.Name = dto.Name;
            position.DeptID= dto.DeptID;
            await _positionRepo.UpdateAsync(position);
            return NoContent();
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            var position = await _positionRepo.GetByIdAsync(id);
            if (position == null)
                return NotFound();
            await _positionRepo.DeleteAsync(id);
            return NoContent();
        }
        // POST: api/positions/bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> BulkCreate([FromBody] BulkPositionDto dto)
        {
            if (dto.Positions == null || !dto.Positions.Any())
                return BadRequest("No positions provided for bulk creation.");
            var positions = dto.Positions.Select(p => new Position
            {
                Name = p.Name,
                    DeptID = p. DeptID
            }).ToList();
            await _positionRepo.BulkInsertAsync(positions);
            return Ok(positions);
        }
    }
}
