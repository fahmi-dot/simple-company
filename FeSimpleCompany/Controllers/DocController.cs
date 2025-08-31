using Microsoft.AspNetCore.Mvc;
using FeSimpleCompany.Services;

namespace FeSimpleCompany.Controllers
{
    public class DocController : Controller
    {
        private readonly DocService _docService;

        public DocController(DocService docService)
        {
            _docService = docService;
        }

        public async Task<IActionResult> Index()
        {
            var docs = await _docService.GetAllDocs();
            return View(docs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "File tidak boleh kosong");
                return View();
            }

            var result = await _docService.ImportDoc(file);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Gagal mengunggah file");
            return View();
        }
    }
}