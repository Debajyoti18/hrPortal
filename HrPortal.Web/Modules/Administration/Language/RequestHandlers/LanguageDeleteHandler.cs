using MyRow = HrPortal.Administration.LanguageRow;

namespace HrPortal.Administration;

public interface ILanguageDeleteHandler : IDeleteHandlerAsync<MyRow> { }

public class LanguageDeleteHandler(IRequestContext context)
    : DeleteRequestHandlerAsync<MyRow>(context), ILanguageDeleteHandler
{
}