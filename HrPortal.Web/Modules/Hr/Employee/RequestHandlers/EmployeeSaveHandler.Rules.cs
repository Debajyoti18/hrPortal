namespace HrPortal.Hr;

public partial class EmployeeSaveHandler
{
    protected override async Task ValidateRequestAsync(CancellationToken cancellationToken = default)
    {
        if (Row.IsAssigned(EmployeeRow.Fields.Stage) && Row.Stage is EmployeeStage stage &&
            (!Enum.IsDefined(stage) ||
                (stage >= EmployeeStage.Resignation || Old?.Stage >= EmployeeStage.Resignation) && stage != Old?.Stage))
            throw new ValidationError("StageManagedByRequests", "Use a lifecycle request to move an employee into resignation or exit.");

        await base.ValidateRequestAsync(cancellationToken);
    }
}
