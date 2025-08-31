using BeSimpleCompany.Data;
using BeSimpleCompany.Dtos;
using BeSimpleCompany.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace BeSimpleCompany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DocController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocResponse>>> GetAllDocs()
        {
            var docs = await _context.Docs
                .Select(d => new DocResponse
                {
                    DocId = d.DocId,
                    DocName = d.DocName,
                    UploadAt = d.UploadAt
                })
                .ToListAsync();

            return Ok(docs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DocResponse>> GetDocById(int id)
        {
            var doc = await _context.Docs
                .Where(d => d.DocId == id)
                .Select(d => new DocResponse
                {
                    DocId = d.DocId,
                    DocName = d.DocName,
                    UploadAt = d.UploadAt
                })
                .FirstOrDefaultAsync();

            if (doc == null)
                return NotFound();

            return doc;
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportDoc(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File tidak ditemukan.");

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);

            var worksheet = package.Workbook.Worksheets[0];
            int rowCount = worksheet.Dimension.End.Row;

            var data = new List<Employee>();

            for (int row = 2; row <= rowCount; row++)
            {
                var employeeName = worksheet.Cells[row, 2].Value?.ToString().Trim();
                var nik = worksheet.Cells[row, 3].Value?.ToString().Trim();
                var branchName = worksheet.Cells[row, 4].Value?.ToString().Trim();
                var positionName = worksheet.Cells[row, 5].Value?.ToString().Trim();
                var contractStartDate = worksheet.Cells[row, 6].Value?.ToString().Trim();
                var contractEndDate = worksheet.Cells[row, 7].Value?.ToString().Trim();

                var branch = await _context.Branches.FirstOrDefaultAsync(b => b.BranchName == branchName);
                if (branch == null && !string.IsNullOrEmpty(branchName))
                {
                    branch = new Branch { BranchName = branchName };
                    _context.Branches.Add(branch);
                    await _context.SaveChangesAsync();
                }

                var position = await _context.Positions.FirstOrDefaultAsync(p => p.PositionName == positionName);
                if (position == null && !string.IsNullOrEmpty(positionName))
                {
                    position = new Position { PositionName = positionName };
                    _context.Positions.Add(position);
                    await _context.SaveChangesAsync();
                }

                data.Add(new Employee
                {
                    EmployeeName = employeeName,
                    NIK = nik,
                    BranchId = branch.BranchId,
                    PositionId = position.PositionId,
                    ContractStartDate = ParseExcelDate(contractStartDate),
                    ContractEndDate = ParseExcelDate(contractEndDate),
                });
            }

            _context.Employees.AddRange(data);
            await _context.SaveChangesAsync();

            var doc = new Doc
            {
                DocName = file.FileName,
                UploadAt = DateTime.UtcNow
            };

            _context.Docs.Add(doc);
            await _context.SaveChangesAsync();

            return Ok();
        }

        private DateTime ParseExcelDate(object value)
        {
            if (value == null) return DateTime.MinValue;

            if (DateTime.TryParse(value.ToString(), out var date))
                return date;

            if (double.TryParse(value.ToString(), out var oaDate))
                return DateTime.FromOADate(oaDate);

            return DateTime.MinValue;
        }

    }
}