using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using ShopEasy.Data;
using ShopEasy.Models;
using System.Diagnostics;

namespace ShopEasy.Controllers
{
    public class HomeController : Controller
    {


        //public IActionResult Index()
        //{
        //return View();
        //}
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Where(p => p.Stock > 0)
                .OrderByDescending(p => p.Id)
                .Take(8)
                .ToListAsync();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
