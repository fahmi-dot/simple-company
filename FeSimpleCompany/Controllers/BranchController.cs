using Microsoft.AspNetCore.Mvc;
using FeSimpleCompany.Dtos;
using FeSimpleCompany.Services;

namespace FeSimpleCompany.Controllers
{
    public class BranchController : Controller
    {
        private readonly BranchService _branchService;

        public BranchController(BranchService branchService)
        {
            _branchService = branchService;
        }

        public async Task<IActionResult> Index()
        {
            var branches = await _branchService.GetAllBranches();
            return View(branches);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BranchRequest request)
        {
            if (ModelState.IsValid)
            {
                await _branchService.CreateBranch(request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchService.GetBranchById(id);
            if (branch == null) return NotFound();

            var request = new BranchRequest
            {
                BranchName = branch.BranchName,
                Address = branch.Address
            };

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BranchRequest request)
        {
            if (ModelState.IsValid)
            {
                await _branchService.UpdateBranch(id, request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var branch = await _branchService.GetBranchById(id);
            if (branch == null) return NotFound();
            return View(branch);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _branchService.DeleteBranch(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
