namespace HrPortal.Hr.Pages;

[PageAuthorize(typeof(SalaryRevisionRow))]
public class SalaryRevisionPage : Controller
{
    [Route("Hr/SalaryRevision")]
    public ActionResult Index()
    {
        return this.GridPage<SalaryRevisionRow>("@/Hr/SalaryRevision/SalaryRevisionPage");
    }
}