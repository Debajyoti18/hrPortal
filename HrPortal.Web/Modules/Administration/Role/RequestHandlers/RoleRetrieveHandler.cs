using MyRow = HrPortal.Administration.RoleRow;

namespace HrPortal.Administration;

public interface IRoleRetrieveHandler : IRetrieveHandlerAsync<MyRow> { }
public class RoleRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandlerAsync<MyRow>(context), IRoleRetrieveHandler
{
}