using MyRow = HrPortal.Administration.LanguageRow;

namespace HrPortal.Administration;

public interface ILanguageListHandler : IListHandlerAsync<MyRow> { }

public class LanguageListHandler(IRequestContext context)
    : ListRequestHandlerAsync<MyRow>(context), ILanguageListHandler
{
}