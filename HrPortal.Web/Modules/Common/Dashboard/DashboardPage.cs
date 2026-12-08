using HrPortal.Hr;

namespace HrPortal.Common.Pages;

public class DashboardPage : Controller
{
    [PageAuthorize(HrPermissions.Employees.Read), HttpGet, Route("~/")]
    public ActionResult Index([FromServices] IPermissionService permissions)
    {
        return View(MVC.Views.Common.Dashboard.DashboardIndex,
            permissions.HasPermission(HrPermissions.Employees.Manage));
    }
}
