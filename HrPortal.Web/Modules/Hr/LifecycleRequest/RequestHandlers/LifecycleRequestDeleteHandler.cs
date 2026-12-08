using MyRow = HrPortal.Hr.LifecycleRequestRow;

namespace HrPortal.Hr;

public interface ILifecycleRequestDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class LifecycleRequestDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    ILifecycleRequestDeleteHandler
{
}