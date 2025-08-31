using BeSimpleCompany.Data;
using BeSimpleCompany.Dtos;
using BeSimpleCompany.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeSimpleCompany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeResponse>> CreateEmployee(EmployeeRequest request)
        {
            var employee = new Employee
            {
                EmployeeName = request.EmployeeName,
                NIK = request.NIK,
                BranchId = request.BranchId,
                PositionId = request.PositionId,
                ContractStartDate = request.ContractStartDate,
                ContractEndDate = request.ContractEndDate
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var response = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Position)
                .Where(e => e.EmployeeId == employee.EmployeeId)
                .Select(e => new EmployeeResponse
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    NIK = e.NIK,
                    ContractStartDate = e.ContractStartDate,
                    ContractEndDate = e.ContractEndDate,
                    BranchName = e.Branch.BranchName,
                    PositionName = e.Position.PositionName
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.EmployeeId }, response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetAllEmployees()
        {
            var employees = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Position)
                .Select(e => new EmployeeResponse
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    NIK = e.NIK,
                    BranchName = e.Branch.BranchName,
                    PositionName = e.Position.PositionName,
                    ContractStartDate = e.ContractStartDate,
                    ContractEndDate = e.ContractEndDate
                })
                .ToListAsync();

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeResponse>> GetEmployeeById(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Position)
                .Where(e => e.EmployeeId == id)
                .Select(e => new EmployeeResponse
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    NIK = e.NIK,
                    BranchName = e.Branch.BranchName,
                    PositionName = e.Position.PositionName,
                    ContractStartDate = e.ContractStartDate,
                    ContractEndDate = e.ContractEndDate
                })
                .FirstOrDefaultAsync();

            if (employee == null)
                return NotFound();

            return employee;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeRequest request)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            employee.EmployeeName = request.EmployeeName;
            employee.NIK = request.NIK;
            employee.ContractStartDate = request.ContractStartDate;
            employee.ContractEndDate = request.ContractEndDate;
            employee.BranchId = request.BranchId;
            employee.PositionId = request.PositionId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
