using MyRow = HrPortal.Administration.LanguageRow;

namespace HrPortal.Administration;

public interface ILanguageRetrieveHandler : IRetrieveHandlerAsync<MyRow> { }

public class LanguageRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandlerAsync<MyRow>(context), ILanguageRetrieveHandler
{
}