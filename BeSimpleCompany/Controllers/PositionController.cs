using BeSimpleCompany.Data;
using BeSimpleCompany.Dtos;
using BeSimpleCompany.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeSimpleCompany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PositionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<PositionResponse>> CreatePosition(PositionRequest request)
        {
            var position = new Position
            {
                PositionName = request.PositionName,
            };

            _context.Positions.Add(position);
            await _context.SaveChangesAsync();

            var response = await _context.Positions
                .Where(p => p.PositionId == position.PositionId)
                .Select(p => new PositionResponse
                {
                    PositionId = p.PositionId,
                    PositionName = p.PositionName
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetPositionById), new { id = position.PositionId }, response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PositionResponse>>> GetAllPositions()
        {
            var position = await _context.Positions
                .Select(p => new PositionResponse
                {
                    PositionId = p.PositionId,
                    PositionName = p.PositionName
                })
                .ToListAsync();

            return Ok(position);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PositionResponse>> GetPositionById(int id)
        {
            var position = await _context.Positions
                .Where(p => p.PositionId == id)
                .Select(p => new PositionResponse
                {
                    PositionId = p.PositionId,
                    PositionName = p.PositionName
                })
                .FirstOrDefaultAsync();

            if (position == null)
                return NotFound();

            return position;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePosition(int id, PositionRequest request)
        {
            var position = await _context.Positions.FindAsync(id);
            if (position == null)
                return NotFound();

            position.PositionName = request.PositionName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            var position = await _context.Positions.FindAsync(id);
            if (position == null)
                return NotFound();

            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
