namespace HrPortal.Hr.Pages;

[PageAuthorize(typeof(LifecycleRequestRow))]
public class LifecycleRequestPage : Controller
{
    [Route("Hr/LifecycleRequest")]
    public ActionResult Index()
    {
        return this.GridPage<LifecycleRequestRow>("@/Hr/LifecycleRequest/LifecycleRequestPage");
    }
}