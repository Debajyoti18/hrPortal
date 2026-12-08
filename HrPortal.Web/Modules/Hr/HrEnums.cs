namespace HrPortal.Hr;

[EnumKey("Hr.EmployeeStage")]
public enum EmployeeStage
{
    Onboarding = 0,
    Probation = 1,
    Confirmed = 2,
    Resignation = 3,
    Exit = 4
}

[EnumKey("Hr.LifecycleRequestType")]
public enum LifecycleRequestType
{
    Promotion = 0,
    Transfer = 1,
    [DescriptionText("Salary revision")] SalaryRevision = 2,
    Resignation = 3,
    [DescriptionText("Exit clearance")] ExitClearance = 4
}

[EnumKey("Hr.LifecycleRequestStatus")]
public enum LifecycleRequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

[EnumKey("Hr.ComplaintStatus")]
public enum ComplaintStatus
{
    Open = 0,
    Resolved = 1
}
