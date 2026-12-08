using MyRow = HrPortal.Hr.ComplaintRow;

namespace HrPortal.Hr;

public interface IComplaintRetrieveHandler : IRetrieveHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class ComplaintRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandlerAsync<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IComplaintRetrieveHandler
{
}