using MyRow = HrPortal.Hr.EmployeeRow;

namespace HrPortal.Hr;

public interface IEmployeeRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class EmployeeRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IEmployeeRetrieveHandler
{
}