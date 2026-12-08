using HrPortal.Administration;
using Serenity.Web;

namespace HrPortal.Hr;

[LookupScript("Hr.Users", Permission = HrPermissions.Employees.Manage)]
public sealed class HrUserLookup(ISqlConnections connections) : RowLookupScript<UserRow>(connections)
{
    protected override void PrepareQuery(SqlQuery query)
    {
        base.PrepareQuery(query);
        query.Where(UserRow.Fields.IsActive == 1);
    }
}
