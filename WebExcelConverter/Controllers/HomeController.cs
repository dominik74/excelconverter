using Microsoft.AspNetCore.Mvc;
using ExcelToJsonWeb.Helpers;
using WebExcelConverter.Models;
using WebExcelConverter.Services;

namespace WebExcelConverter.Controllers
{
    public class HomeController : Controller
    {
        private readonly ExcelService _excelService;

        public HomeController(ExcelService excelService)
        {
            _excelService = excelService;
        }

        public IActionResult Index()
        {
            SetInitialViewBagState();
            return View();
        }

        [HttpPost]
        public IActionResult UploadFile(UploadModel model)
        {
            if (model.File == null || model.File.Length == 0)
            {
                SetInitialViewBagState();
                ViewBag.Message = Constants.FileNotSelected;
                return View("Index");
            }

            if (Path.GetExtension(model.File.FileName).ToLower() != Constants.ExcelFileExtension)
            {
                SetInitialViewBagState();
                ViewBag.Message = Constants.InvalidFileType;
                return View("Index");
            }

            try
            {
                string outputFilePath = _excelService.Convert(model.File.OpenReadStream(), model.File.FileName, model.OutputFormat);

                SetInitialViewBagState();
                ViewBag.OutputFilePath = Path.GetFileName(outputFilePath);
                ViewBag.OutputFileExt = Path.GetExtension(outputFilePath).Substring(1).ToUpper();
                ViewBag.Message = Constants.ConversionSuccess;

                return View("Index");
            }
            catch (System.Exception ex)
            {
                SetInitialViewBagState();
                ViewBag.Message = $"{Constants.ErrorPrefix} {ex.Message}";
                return View("Index");
            }
        }

        public IActionResult DownloadFile(string fileName)
        {
            string filePath = Path.Combine(Path.GetTempPath(), fileName);
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "application/json", fileName);
            }
            return NotFound();
        }

        private void SetInitialViewBagState()
        {
            ViewBag.AllOutputFormats = _excelService.GetAllOutputFormats();
        }
    }
}

