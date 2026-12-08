using MyRow = HrPortal.Hr.ComplaintRow;

namespace HrPortal.Hr;

public interface IComplaintSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public partial class ComplaintSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IComplaintSaveHandler
{
}