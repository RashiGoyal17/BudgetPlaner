using BudgetPlaner.Data;
using BudgetPlaner.DTOs;
using BudgetPlaner.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BudgetPlaner.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Policy = "UserOnly")]  // All actions require at least User role
    public class BudgetPlansController : Controller
    {

        private readonly AppDbContext _db;
        public BudgetPlansController(AppDbContext db) => _db = db;

        [HttpPost("bulk")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<int>> Bulk([FromBody] IEnumerable<BudgetPlanUpsertDTO> items)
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

            var affected = await cmd.ExecuteNonQueryAsync();
            return Ok(affected);
        }



        [HttpGet]
        public async Task<ActionResult<PagedResult<BudgetPlanDto>>> Get(
        [FromQuery] string? projectCodeOrName,  // Changed: Accept code OR name
        [FromQuery] string? employeeCodeOrName, // Changed: Accept code OR name
        [FromQuery] short? year,
        [FromQuery] byte? monthId,
        [FromQuery] string? monthName,          // New: Optional month name filter
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
        {
            var query = _db.BudgetPlans
                .AsNoTracking()
                .Include(x => x.Project)
                .Include(x => x.Employee)
                .Include(x => x.Status)
                .AsQueryable();

            // Project filter: by code OR name (case-insensitive partial match)
            if (!string.IsNullOrEmpty(projectCodeOrName))
            {
                query = query.Where(x =>
                    EF.Functions.Like(x.Project.Code, $"%{projectCodeOrName}%") ||
                    EF.Functions.Like(x.Project.Name, $"%{projectCodeOrName}%"));
            }

            // Employee filter: by code OR name (case-insensitive partial match)
            if (!string.IsNullOrEmpty(employeeCodeOrName))
            {
                query = query.Where(x =>
                    EF.Functions.Like(x.Employee.EmployeeCode, $"%{employeeCodeOrName}%") ||
                    EF.Functions.Like(x.Employee.FirstName + " " + x.Employee.LastName, $"%{employeeCodeOrName}%"));
            }

            if (year.HasValue)
                query = query.Where(x => x.Year == year.Value);

            if (monthId.HasValue)
                query = query.Where(x => x.MonthId == monthId.Value);

            // New: Month name filter (map to ID via join)
            if (!string.IsNullOrEmpty(monthName))
            {
                var month = await _db.Months.FirstOrDefaultAsync(m =>
                    EF.Functions.Like(m.Name, $"%{monthName}%"));
                if (month != null)
                {
                    query = query.Where(x => x.MonthId == month.MonthId);
                }
                else
                {
                    // If no matching month, return empty (or handle gracefully)
                    return Ok(new PagedResult<BudgetPlanDto>(0, new List<BudgetPlanDto>()));
                }
            }

            var total = await query.CountAsync();

            // Apply sorting with case-insensitive collation
            query = ApplySorting(query, sortBy, sortDir);

            var items = await query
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

        private static IQueryable<BudgetPlan> ApplySorting(IQueryable<BudgetPlan> query, string? sortBy, string? sortDir)
        {
            var ascending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase) ? false : true;
            var collate = "SQL_Latin1_General_CP1_CI_AS"; // Case-insensitive collation

            // Apply collation to all string sorts
            return sortBy?.ToLowerInvariant() switch
            {
                "projectcode" or "projectname" => ascending
                    ? query.OrderBy(x => EF.Functions.Collate(x.Project.Code, collate))
                    : query.OrderByDescending(x => EF.Functions.Collate(x.Project.Code, collate)),
                "employeecode" or "employeename" => ascending
                    ? query.OrderBy(x => EF.Functions.Collate(x.Employee.EmployeeCode, collate))
                    : query.OrderByDescending(x => EF.Functions.Collate(x.Employee.EmployeeCode, collate)),
                "year" => ascending ? query.OrderBy(x => x.Year) : query.OrderByDescending(x => x.Year),
                "monthid" or "monthname" => ascending ? query.OrderBy(x => x.MonthId) : query.OrderByDescending(x => x.MonthId),
                "budgetallocated" => ascending ? query.OrderBy(x => x.BudgetAllocated) : query.OrderByDescending(x => x.BudgetAllocated),
                "hoursplanned" => ascending ? query.OrderBy(x => x.HoursPlanned) : query.OrderByDescending(x => x.HoursPlanned),
                "status" => ascending
                    ? query.OrderBy(x => EF.Functions.Collate(x.Status.Name, collate))
                    : query.OrderByDescending(x => EF.Functions.Collate(x.Status.Name, collate)),
                "comments" => ascending
                    ? query.OrderBy(x => EF.Functions.Collate(x.Comments, collate))
                    : query.OrderByDescending(x => EF.Functions.Collate(x.Comments, collate)),
                _ => query.OrderBy(x => x.ProjectId).ThenBy(x => x.EmployeeId).ThenBy(x => x.Year).ThenBy(x => x.MonthId)
            };
        }


        // 1) DELETE single by id (optional If-Match header for rowversion)
        [HttpDelete("{id:long}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(long id, [FromHeader(Name = "If-Match")] string? ifMatch)
        {
            var plan = await _db.BudgetPlans.FindAsync(id);
            if (plan == null) return NotFound();

            // If client supplied If-Match header (base64 of RowVersion), verify it
            if (!string.IsNullOrEmpty(ifMatch))
            {
                byte[] expected;
                try { expected = Convert.FromBase64String(ifMatch); }
                catch (FormatException) { return BadRequest("Invalid If-Match header"); }

                if (!plan.RowVersion.SequenceEqual(expected))
                    return StatusCode(StatusCodes.Status412PreconditionFailed, "Row version mismatch.");
            }

            _db.BudgetPlans.Remove(plan);

            try
            {
                await _db.SaveChangesAsync();
                return NoContent(); // 204
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("Concurrency conflict: resource was modified by someone else.");
            }
        }

        // 2) Bulk delete by list of ids (POST used for convenience)
        [HttpPost("bulk-delete")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> BulkDelete([FromBody] long[] ids)
        {
            if (ids == null || ids.Length == 0) return BadRequest("No ids supplied.");

            var items = await _db.BudgetPlans.Where(x => ids.Contains(x.BudgetPlanId)).ToListAsync();
            if (!items.Any()) return NotFound();

            // Optional: wrap in a transaction if you want all-or-nothing
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                _db.BudgetPlans.RemoveRange(items);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                // log the exception in production
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // 3) Delete by composite key (projectCode + employeeCode + year + monthId)
        // Useful if the front-end only knows the codes (not the numeric IDs)
        [HttpDelete("by-key")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteByKey([FromQuery] string projectCode, [FromQuery] string employeeCode, [FromQuery] short year, [FromQuery] byte monthId)
        {
            if (string.IsNullOrEmpty(projectCode) || string.IsNullOrEmpty(employeeCode))
                return BadRequest("projectCode and employeeCode are required.");

            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Code == projectCode);
            if (project == null) return NotFound($"Project {projectCode} not found.");

            var employee = await _db.Employees.FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode);
            if (employee == null) return NotFound($"Employee {employeeCode} not found.");

            var plan = await _db.BudgetPlans.FirstOrDefaultAsync(x =>
                x.ProjectId == project.ProjectId && x.EmployeeId == employee.EmployeeId &&
                x.Year == year && x.MonthId == monthId);

            if (plan == null) return NotFound();

            _db.BudgetPlans.Remove(plan);
            await _db.SaveChangesAsync();
            return NoContent();
        }

    }
}
