namespace HrPortal.Hr;

public partial class ComplaintSaveHandler
{
    protected override async Task ValidateRequestAsync(CancellationToken cancellationToken = default)
    {
        if (IsCreate)
            Row.EmployeeId = await EmployeeOwnership.EmployeeForCreateAsync(Context, UnitOfWork.Connection,
                HrPermissions.Complaints.Manage, Row.EmployeeId, cancellationToken);

        if (IsCreate && (string.IsNullOrWhiteSpace(Row.Category) ||
            string.IsNullOrWhiteSpace(Row.Subject) || string.IsNullOrWhiteSpace(Row.Details)))
            throw new ValidationError("ComplaintDetailsRequired", "Enter a category, subject, and details.");

        await base.ValidateRequestAsync(cancellationToken);
    }

    protected override async Task SetInternalFieldsAsync(CancellationToken cancellationToken = default)
    {
        await base.SetInternalFieldsAsync(cancellationToken);
        if (IsCreate)
        {
            Row.Status = ComplaintStatus.Open;
            Row.CreatedOn = DateTime.UtcNow;
        }
    }
}
