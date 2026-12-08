namespace HrPortal.Hr;

internal static class LifecycleRules
{
    internal static async Task RequireEligibleAsync(IDbConnection connection, int employeeId,
        LifecycleRequestType type, CancellationToken cancellationToken)
    {
        var employee = EmployeeRow.Fields;
        var profile = await connection.TryFirstAsync<EmployeeRow>(
            query => query.Select(employee.Stage).Where(employee.EmployeeId == employeeId), cancellationToken);
        if (profile?.Stage is not EmployeeStage stage || stage == EmployeeStage.Exit)
            throw new ValidationError("EmployeeUnavailable", "This employee cannot start or advance a request.");

        if (type == LifecycleRequestType.Resignation && stage == EmployeeStage.Resignation)
            throw new ValidationError("AlreadyResigned", "Resignation has already been approved.");

        if (type != LifecycleRequestType.ExitClearance)
            return;

        var request = LifecycleRequestRow.Fields;
        var approved = stage == EmployeeStage.Resignation &&
            await connection.ExistsAsync<LifecycleRequestRow>(
                request.EmployeeId == employeeId &
                request.RequestType == (int)LifecycleRequestType.Resignation &
                request.Status == (int)LifecycleRequestStatus.Approved, cancellationToken);

        if (!approved)
            throw new ValidationError("ResignationRequired", "Exit clearance is available after HR approves the resignation.");
    }
}
