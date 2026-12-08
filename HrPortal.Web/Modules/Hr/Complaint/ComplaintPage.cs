namespace HrPortal.Hr.Pages;

[PageAuthorize(typeof(ComplaintRow))]
public class ComplaintPage : Controller
{
    [Route("Hr/Complaint")]
    public ActionResult Index()
    {
        return this.GridPage<ComplaintRow>("@/Hr/Complaint/ComplaintPage");
    }
}