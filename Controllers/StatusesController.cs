using BudgetPlaner.Data;
using Microsoft.AspNetCore.Mvc;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusesController : Controller
    {
        private readonly AppDbContext _db;
        public StatusesController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Get() =>
            Ok(_db.PlanStatuses.Select(s => new { s.StatusId, s.Name }).ToList());

        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
