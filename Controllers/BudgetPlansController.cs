using BudgetPlaner.Data;
using BudgetPlaner.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetPlansController : Controller
    {

        private readonly AppDbContext _db;
        public BudgetPlansController(AppDbContext db) => _db = db;

        [HttpPost("bulk")]
        public async Task<IActionResult> Bulk([FromBody] IEnumerable<BudgetPlanUpsertDTO> items)
        {
            // Build DataTable matching TVP
            var table = new DataTable();
            table.Columns.Add("ProjectCode", typeof(string));
            table.Columns.Add("EmployeeCode", typeof(string));
            table.Columns.Add("Year", typeof(short));
            table.Columns.Add("MonthId", typeof(byte));
            table.Columns.Add("BudgetAllocated", typeof(decimal));
            table.Columns.Add("HoursPlanned", typeof(decimal));
            table.Columns.Add("StatusName", typeof(string));
            table.Columns.Add("Comments", typeof(string));

            foreach (var i in items)
            {
                table.Rows.Add(i.ProjectCode, i.EmployeeCode, i.Year, i.MonthId,
                               i.BudgetAllocated, i.HoursPlanned, i.StatusName, i.Comments);
            }

            var connection = _db.Database.GetDbConnection();
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = "dbo.UpsertBudgetPlans";
            cmd.CommandType = CommandType.StoredProcedure;

            var param = new SqlParameter
            {
                ParameterName = "@plans",
                SqlDbType = System.Data.SqlDbType.Structured,
                TypeName = "dbo.BudgetPlanUpsertType",
                Value = table
            };
            cmd.Parameters.Add(param);

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return NoContent();
        }



        [HttpGet]
        public async Task<ActionResult<PagedResult<BudgetPlanDto>>> Get(
    [FromQuery] string? projectCode,
    [FromQuery] string? employeeCode,
    [FromQuery] short? year,
    [FromQuery] byte? monthId,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 50)
        {
            var query = _db.BudgetPlans
                .AsNoTracking()
                .Include(x => x.Project)
                .Include(x => x.Employee)
                .Include(x => x.Status)
                .AsQueryable();

            if (!string.IsNullOrEmpty(projectCode))
                query = query.Where(x => x.Project.Code == projectCode);

            if (!string.IsNullOrEmpty(employeeCode))
                query = query.Where(x => x.Employee.EmployeeCode == employeeCode);

            if (year.HasValue)
                query = query.Where(x => x.Year == year.Value);

            if (monthId.HasValue)
                query = query.Where(x => x.MonthId == monthId.Value);

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.ProjectId).ThenBy(x => x.EmployeeId).ThenBy(x => x.Year).ThenBy(x => x.MonthId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new BudgetPlanDto(
                    x.BudgetPlanId,
                    x.Project.Code,
                    x.Employee.EmployeeCode,
                    x.Year,
                    x.MonthId,
                    x.BudgetAllocated,
                    x.HoursPlanned,
                    x.BudgetAllocated * x.HoursPlanned,
                    x.Status.Name,
                    x.Comments
                ))
                .ToListAsync();

            return Ok(new PagedResult<BudgetPlanDto>(total, items));
        }


        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
