using MyRow = HrPortal.Administration.UserRow;

namespace HrPortal.Administration;

public interface IUserListHandler : IListHandlerAsync<MyRow, UserListRequest, ListResponse<MyRow>> { }

public class UserListHandler(IRequestContext context)
    : ListRequestHandlerAsync<MyRow, UserListRequest, ListResponse<MyRow>>(context), IUserListHandler
{
}
