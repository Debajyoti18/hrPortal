using MyRow = HrPortal.Hr.EmployeeRow;

namespace HrPortal.Hr;

public interface IEmployeeDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class EmployeeDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    IEmployeeDeleteHandler
{
}