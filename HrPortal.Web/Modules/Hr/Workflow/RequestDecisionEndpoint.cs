namespace HrPortal.Hr.Endpoints;

public sealed class DecideRequest : ServiceRequest
{
    public int RequestId { get; set; }
    public LifecycleRequestStatus? Decision { get; set; }
    public string? Note { get; set; }
}

[Route("Services/Hr/RequestDecision/[action]")]
[ConnectionKey(typeof(LifecycleRequestRow)), ServiceAuthorize(HrPermissions.Requests.Manage)]
public sealed class RequestDecisionEndpoint : ServiceEndpoint
{
    [HttpPost]
    public async Task<ServiceResponse> Decide(IUnitOfWork uow, DecideRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Decision is not (LifecycleRequestStatus.Approved or LifecycleRequestStatus.Rejected))
            throw new ValidationError("DecisionRequired", "Choose approve or reject.");

        var note = WorkflowNote.Required(request.Note);
        var connection = uow.Connection;
        var fields = LifecycleRequestRow.Fields;
        var existing = await connection.TryFirstAsync<LifecycleRequestRow>(
            query => query.Select(fields.EmployeeId, fields.RequestType, fields.Status)
                .Where(fields.RequestId == request.RequestId), cancellationToken);

        if (existing?.Status != LifecycleRequestStatus.Pending)
            throw new ValidationError("RequestUnavailable", "This request is no longer pending.");

        var approving = request.Decision == LifecycleRequestStatus.Approved;
        if (approving)
            await LifecycleRules.RequireEligibleAsync(connection, existing.EmployeeId!.Value,
                existing.RequestType!.Value, cancellationToken);

        var changed = await new SqlUpdate(fields.TableName)
            .Set(fields.Status, (int)request.Decision.Value)
            .Set(fields.DecidedOn, DateTime.UtcNow)
            .Set(fields.DecisionNote, note)
            .Where(new Criteria(fields.RequestId.Name) == request.RequestId &
                new Criteria(fields.Status.Name) == (int)LifecycleRequestStatus.Pending)
            .ExecuteAsync(connection, ExpectedRows.ZeroOrOne, cancellationToken: cancellationToken);

        if (changed != 1)
            throw new ValidationError("RequestUnavailable", "This request is no longer pending.");

        EmployeeStage? nextStage = existing.RequestType switch
        {
            LifecycleRequestType.Resignation => EmployeeStage.Resignation,
            LifecycleRequestType.ExitClearance => EmployeeStage.Exit,
            _ => null
        };

        if (approving && nextStage is EmployeeStage stage)
        {
            var employee = EmployeeRow.Fields;
            await new SqlUpdate(employee.TableName)
                .Set(employee.Stage, (int)stage)
                .Where(new Criteria(employee.EmployeeId.Name) == existing.EmployeeId!.Value)
                .ExecuteAsync(connection, ExpectedRows.One, cancellationToken: cancellationToken);
        }

        return new ServiceResponse();
    }
}
