using MyRow = HrPortal.Administration.UserRow;

namespace HrPortal.Administration;

public interface IUserRetrieveHandler : IRetrieveHandlerAsync<MyRow> { }

public class UserRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandlerAsync<MyRow>(context), IUserRetrieveHandler
{
}