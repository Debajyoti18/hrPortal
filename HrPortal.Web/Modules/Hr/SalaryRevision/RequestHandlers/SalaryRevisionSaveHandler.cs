using MyRow = HrPortal.Hr.SalaryRevisionRow;

namespace HrPortal.Hr;

public interface ISalaryRevisionSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public partial class SalaryRevisionSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ISalaryRevisionSaveHandler
{
}