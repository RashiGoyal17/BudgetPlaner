using BudgetPlaner.Data;
using Microsoft.AspNetCore.Mvc;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MonthsController : Controller
    {

        private readonly AppDbContext _db;
        public MonthsController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Get() =>
            Ok(_db.Months.Select(m => new { m.MonthId, m.Name }).ToList());

        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
