using ItemCSV.Repository;
using ItemCSV.Services;
using Microsoft.AspNetCore.Mvc;

namespace ItemCSV.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly ItemRepository _repo;
        private readonly CsvService _csvService;

        public ItemController(ItemRepository repo, CsvService csvService)
        {
            _repo = repo;
            _csvService = csvService;
        }

        [HttpPost("upload")]
        public IActionResult UploadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty");

            // Save uploaded file temporarily
            var tempPath = Path.GetTempFileName();
            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Read items from CSV
            var items = _csvService.ReadItemsFromCsv(tempPath);

            // Save to DB
            _repo.InsertItems(items);

            return Ok(new { message = $"{items.Count} items uploaded successfully" });
        }

        [HttpGet]
        public IActionResult GetAllItems()
        {
            var items = _repo.GetAllItems();
            return Ok(items);
        }
    }
}