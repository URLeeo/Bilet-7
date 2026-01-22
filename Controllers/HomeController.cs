using System.Diagnostics;
using Bilet_7.Data;
using Bilet_7.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet_7.Controllers
{
    public class HomeController(ILogger<HomeController> logger , ApplicationDbContext context) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly ApplicationDbContext _context = context;

        public IActionResult Index()
        {
            var data = _context.teamDatas.ToList();
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
