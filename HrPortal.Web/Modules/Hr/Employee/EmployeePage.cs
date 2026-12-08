namespace HrPortal.Hr.Pages;

[PageAuthorize(HrPermissions.Employees.Manage)]
public class EmployeePage : Controller
{
    [Route("Hr/Employee")]
    public ActionResult Index()
    {
        return this.GridPage<EmployeeRow>("@/Hr/Employee/EmployeePage");
    }
}