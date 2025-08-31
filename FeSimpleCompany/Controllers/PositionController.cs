using Microsoft.AspNetCore.Mvc;
using FeSimpleCompany.Dtos;
using FeSimpleCompany.Services;

namespace FeSimpleCompany.Controllers
{
    public class PositionController : Controller
    {
        private readonly PositionService _positionService;

        public PositionController(PositionService positionService)
        {
            _positionService = positionService;
        }

        public async Task<IActionResult> Index()
        {
            var positions = await _positionService.GetAllPositions();
            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PositionRequest request)
        {
            if (ModelState.IsValid)
            {
                await _positionService.CreatePosition(request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var position = await _positionService.GetPositionById(id);
            if (position == null) return NotFound();

            var request = new PositionRequest
            {
                PositionName = position.PositionName,
            };

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PositionRequest request)
        {
            if (ModelState.IsValid)
            {
                await _positionService.UpdatePosition(id, request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var position = await _positionService.GetPositionById(id);
            if (position == null) return NotFound();
            return View(position);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _positionService.DeletePosition(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
