using Ems.Application.Common.Interfaces;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ems.Web.Controllers;

/// <summary>
/// Shared base with tenant scoping and DataTables helpers. CompanyId is resolved from the
/// authenticated principal and enforced on every query (application-layer row-level tenancy).
/// </summary>
public abstract class AppControllerBase : Controller
{
    protected readonly ICurrentUserService CurrentUser;

    protected AppControllerBase(ICurrentUserService currentUser) => CurrentUser = currentUser;

    protected long CompanyId => CurrentUser.CompanyId;

    protected IActionResult Saved(long id) => Json(new { success = true, id });
    protected IActionResult Saved() => Json(new { success = true });
    protected IActionResult Failure(string error) => Json(new { success = false, error });

    protected DataTablesResponse<T> Page<T>(int draw, IReadOnlyList<T> data, int total, int filtered)
        => new() { draw = draw, data = data, recordsTotal = total, recordsFiltered = filtered };
}
