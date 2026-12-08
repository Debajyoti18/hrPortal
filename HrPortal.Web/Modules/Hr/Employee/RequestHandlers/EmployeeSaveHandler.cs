using MyRow = HrPortal.Hr.EmployeeRow;

namespace HrPortal.Hr;

public interface IEmployeeSaveHandler : ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public partial class EmployeeSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IEmployeeSaveHandler
{
}