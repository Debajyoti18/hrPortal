using MyRow = HrPortal.Hr.ComplaintRow;

namespace HrPortal.Hr;

public interface IComplaintListHandler : IListHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>> { }

public class ComplaintListHandler(IRequestContext context) :
    ListRequestHandlerAsync<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IComplaintListHandler
{
}