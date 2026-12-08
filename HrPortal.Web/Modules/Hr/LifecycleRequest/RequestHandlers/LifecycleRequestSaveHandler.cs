using MyRow = HrPortal.Hr.LifecycleRequestRow;

namespace HrPortal.Hr;

public interface ILifecycleRequestSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public partial class LifecycleRequestSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ILifecycleRequestSaveHandler
{
}