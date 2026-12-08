using MyRow = HrPortal.Hr.EmployeeRow;

namespace HrPortal.Hr;

public interface IEmployeeListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class EmployeeListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IEmployeeListHandler
{
}