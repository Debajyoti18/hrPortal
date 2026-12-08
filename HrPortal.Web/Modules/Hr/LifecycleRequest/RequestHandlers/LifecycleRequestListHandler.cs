using MyRow = HrPortal.Hr.LifecycleRequestRow;

namespace HrPortal.Hr;

public interface ILifecycleRequestListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class LifecycleRequestListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ILifecycleRequestListHandler
{
}