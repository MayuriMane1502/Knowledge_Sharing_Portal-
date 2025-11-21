using KnowledgeSharingPortal.Data;
using KnowledgeSharingPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace KnowledgeSharingPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStatsService _statsService;

        public HomeController(ApplicationDbContext context, IStatsService statsService)
        {
            _context = context;
            _statsService = statsService;
        }
        public async Task<IActionResult> IndexAsync()
        {
            var stats = await _statsService.GetStatsAsync(); 
            return View(stats);
        }

        public async Task<IActionResult> AboutAsync()
        {
            var stats = await _statsService.GetStatsAsync();
            return View(stats);
        }

        // API endpoint for AJAX call (optional)
        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _statsService.GetStatsAsync();
            return Ok(stats);
        }


        public IActionResult Features()
        {
            return View();
        }
    }
}