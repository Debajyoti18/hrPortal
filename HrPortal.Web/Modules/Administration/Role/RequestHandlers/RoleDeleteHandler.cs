using MyRow = HrPortal.Administration.RoleRow;

namespace HrPortal.Administration;

public interface IRoleDeleteHandler : IDeleteHandlerAsync<MyRow> { }

public class RoleDeleteHandler(IRequestContext context)
    : DeleteRequestHandlerAsync<MyRow>(context), IRoleDeleteHandler
{
}