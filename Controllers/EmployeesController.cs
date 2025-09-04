using BudgetPlaner.Data;
using Microsoft.AspNetCore.Mvc;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Get() =>
            Ok(_db.Employees.Select(e => new { e.EmployeeCode, Name = e.FirstName + " " + e.LastName }).ToList());

        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
