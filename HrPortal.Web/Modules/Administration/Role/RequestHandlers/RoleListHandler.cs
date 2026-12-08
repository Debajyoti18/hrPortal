using MyRow = HrPortal.Administration.RoleRow;

namespace HrPortal.Administration;

public interface IRoleListHandler : IListHandlerAsync<MyRow> { }

public class RoleListHandler(IRequestContext context)
    : ListRequestHandlerAsync<MyRow>(context), IRoleListHandler
{
}