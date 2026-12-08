namespace HrPortal.Hr.Endpoints;

public sealed class ResolveComplaintRequest : ServiceRequest
{
    public int ComplaintId { get; set; }
    public string? Note { get; set; }
}

[Route("Services/Hr/ComplaintResolution/[action]")]
[ConnectionKey(typeof(ComplaintRow)), ServiceAuthorize(HrPermissions.Complaints.Manage)]
public sealed class ComplaintResolutionEndpoint : ServiceEndpoint
{
    [HttpPost]
    public async Task<ServiceResponse> Resolve(IUnitOfWork uow, ResolveComplaintRequest request,
        CancellationToken cancellationToken = default)
    {
        var note = WorkflowNote.Required(request.Note);
        var fields = ComplaintRow.Fields;
        var changed = await new SqlUpdate(fields.TableName)
            .Set(fields.Status, (int)ComplaintStatus.Resolved)
            .Set(fields.ResolutionNote, note)
            .Where(new Criteria(fields.ComplaintId.Name) == request.ComplaintId &
                new Criteria(fields.Status.Name) == (int)ComplaintStatus.Open)
            .ExecuteAsync(uow.Connection, ExpectedRows.ZeroOrOne, cancellationToken: cancellationToken);

        if (changed != 1)
            throw new ValidationError("ComplaintUnavailable", "This complaint is no longer open.");

        return new ServiceResponse();
    }
}
