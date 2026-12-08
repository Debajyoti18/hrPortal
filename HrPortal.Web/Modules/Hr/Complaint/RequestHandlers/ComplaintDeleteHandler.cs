using MyRow = HrPortal.Hr.ComplaintRow;

namespace HrPortal.Hr;

public interface IComplaintDeleteHandler : IDeleteHandlerAsync<MyRow, DeleteRequest, DeleteResponse> { }

public class ComplaintDeleteHandler(IRequestContext context) :
    DeleteRequestHandlerAsync<MyRow, DeleteRequest, DeleteResponse>(context),
    IComplaintDeleteHandler
{
}