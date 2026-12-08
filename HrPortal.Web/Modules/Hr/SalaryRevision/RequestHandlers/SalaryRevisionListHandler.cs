using MyRow = HrPortal.Hr.SalaryRevisionRow;

namespace HrPortal.Hr;

public interface ISalaryRevisionListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class SalaryRevisionListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ISalaryRevisionListHandler
{
}