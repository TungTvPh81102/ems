using Ems.Application.Common.Interfaces;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class EmployeesController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public EmployeesController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.Employees.Where(e => e.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(e => e.EmployeeCode.Contains(s) || e.DisplayName.Contains(s) || (e.Email != null && e.Email.Contains(s)));
        }
        var filtered = await query.CountAsync();
        query = req.OrderDir == "desc" ? query.OrderByDescending(e => e.EmployeeCode) : query.OrderBy(e => e.EmployeeCode);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(e => new
            {
                code = e.EmployeeCode,
                displayName = e.DisplayName,
                email = e.Email,
                title = e.Title,
                department = e.Department != null ? e.Department.Name : "",
                status = e.Status.ToString()
            }).ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }
}
