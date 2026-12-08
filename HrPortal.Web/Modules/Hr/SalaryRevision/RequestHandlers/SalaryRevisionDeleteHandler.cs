using MyRow = HrPortal.Hr.SalaryRevisionRow;

namespace HrPortal.Hr;

public interface ISalaryRevisionDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class SalaryRevisionDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    ISalaryRevisionDeleteHandler
{
}