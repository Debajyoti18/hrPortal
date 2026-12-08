using MyRow = HrPortal.Hr.SalaryRevisionRow;

namespace HrPortal.Hr;

public interface ISalaryRevisionRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class SalaryRevisionRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ISalaryRevisionRetrieveHandler
{
}