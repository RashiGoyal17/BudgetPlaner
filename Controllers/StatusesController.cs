using BudgetPlaner.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Policy = "UserOnly")]
    public class StatusesController : Controller
    {
        private readonly AppDbContext _db;
        public StatusesController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Get() =>
            Ok(_db.PlanStatuses.Select(s => new { s.StatusId, s.Name }).ToList());
    }
}
