using BeSimpleCompany.Data;
using BeSimpleCompany.Dtos;
using BeSimpleCompany.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeSimpleCompany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BranchController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<BranchResponse>> CreateBranch(BranchRequest request)
        {
            var branch = new Branch
            {
                BranchName = request.BranchName,
                Address = request.Address
            };

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            var response = await _context.Branches
                .Where(b => b.BranchId == branch.BranchId)
                .Select(b => new BranchResponse
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName,
                    Address = b.Address
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetBranchById), new { id = branch.BranchId }, response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BranchResponse>>> GetAllBranches()
        {
            var branches = await _context.Branches
                .Select(b => new BranchResponse
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName,
                    Address = b.Address
                })
                .ToListAsync();

            return Ok(branches);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BranchResponse>> GetBranchById(int id)
        {
            var branch = await _context.Branches
                .Where(b => b.BranchId == id)
                .Select(b => new BranchResponse
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName,
                    Address = b.Address
                })
                .FirstOrDefaultAsync();

            if (branch == null)
                return NotFound();

            return branch;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBranch(int id, BranchRequest request)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null)
                return NotFound();

            branch.BranchName = request.BranchName;
            branch.Address = request.Address;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null)
                return NotFound();

            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
