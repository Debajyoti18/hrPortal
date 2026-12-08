namespace HrPortal.Hr;

public partial class LifecycleRequestSaveHandler
{
    protected override async Task ValidateRequestAsync(CancellationToken cancellationToken = default)
    {
        if (IsCreate)
        {
            Row.EmployeeId = await EmployeeOwnership.EmployeeForCreateAsync(Context, UnitOfWork.Connection,
                HrPermissions.Requests.Manage, Row.EmployeeId, cancellationToken);

            if (Row.RequestType is not LifecycleRequestType type || !Enum.IsDefined(type))
                throw new ValidationError("RequestTypeRequired", "Choose a valid request type.");

            await LifecycleRules.RequireEligibleAsync(UnitOfWork.Connection, Row.EmployeeId.Value, type, cancellationToken);

            var request = LifecycleRequestRow.Fields;
            if (await UnitOfWork.Connection.ExistsAsync<LifecycleRequestRow>(
                request.EmployeeId == Row.EmployeeId.Value &
                request.RequestType == (int)type &
                request.Status == (int)LifecycleRequestStatus.Pending, cancellationToken))
                throw new ValidationError("AlreadyPending", "This request is already pending.");
        }

        await base.ValidateRequestAsync(cancellationToken);
    }

    protected override async Task SetInternalFieldsAsync(CancellationToken cancellationToken = default)
    {
        await base.SetInternalFieldsAsync(cancellationToken);
        if (IsCreate)
        {
            Row.Status = LifecycleRequestStatus.Pending;
            Row.RequestedOn = DateTime.UtcNow;
        }
    }
}
