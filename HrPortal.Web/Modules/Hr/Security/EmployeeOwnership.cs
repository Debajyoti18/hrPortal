using System.Security.Claims;

namespace HrPortal.Hr;

public interface IEmployeeOwnedRow
{
    Int32Field OwnerUserIdField { get; }
    string ManagePermission { get; }
}

public sealed class EmployeeOwnershipBehavior : IImplicitBehavior, IListBehaviorAsync, IRetrieveBehaviorAsync
{
    private IEmployeeOwnedRow ownedRow = null!;

    public bool ActivateFor(IRow row)
    {
        if (row is not IEmployeeOwnedRow owned)
            return false;

        ownedRow = owned;
        return true;
    }

    public Task OnPrepareQueryAsync(IListRequestHandler handler, SqlQuery query,
        CancellationToken cancellationToken = default)
    {
        ApplyScope(handler.Context, query);
        return Task.CompletedTask;
    }

    public Task OnPrepareQueryAsync(IRetrieveRequestHandler handler, SqlQuery query,
        CancellationToken cancellationToken = default)
    {
        ApplyScope(handler.Context, query);
        return Task.CompletedTask;
    }

    private void ApplyScope(IRequestContext context, SqlQuery query)
    {
        if (!context.Permissions.HasPermission(ownedRow.ManagePermission))
            query.Where(ownedRow.OwnerUserIdField == EmployeeOwnership.UserId(context.User));
    }
}

internal static class EmployeeOwnership
{
    internal static int UserId(ClaimsPrincipal user)
    {
        if (!int.TryParse(user.GetIdentifier(), out var id) || id <= 0)
            throw new ValidationError("AccessDenied", "Sign in with a valid portal account.");

        return id;
    }

    internal static async Task<int> EmployeeForCreateAsync(IRequestContext context, IDbConnection connection,
        string managePermission, int? requestedId, CancellationToken cancellationToken)
    {
        var employee = EmployeeRow.Fields;
        var canManage = context.Permissions.HasPermission(managePermission);
        if (canManage && requestedId is null)
            throw new ValidationError("EmployeeRequired", "Select an employee.");

        var filter = canManage ? employee.EmployeeId == requestedId!.Value : employee.UserId == UserId(context.User);
        var row = await connection.TryFirstAsync<EmployeeRow>(query => query.Select(employee.EmployeeId).Where(filter),
            cancellationToken);

        if (row?.EmployeeId is not int id || requestedId is int supplied && supplied != id)
            throw new ValidationError("EmployeeUnavailable", "The employee record is unavailable for this action.");

        return id;
    }
}
