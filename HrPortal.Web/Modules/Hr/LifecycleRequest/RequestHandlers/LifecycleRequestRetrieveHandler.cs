using MyRow = HrPortal.Hr.LifecycleRequestRow;

namespace HrPortal.Hr;

public interface ILifecycleRequestRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class LifecycleRequestRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ILifecycleRequestRetrieveHandler
{
}