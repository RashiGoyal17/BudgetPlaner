using BudgetPlaner.Data;
using Microsoft.AspNetCore.Mvc;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _db;
        public ProjectsController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Get() =>
            Ok(_db.Projects.Select(p => new { p.Code, p.Name }).ToList());

        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
