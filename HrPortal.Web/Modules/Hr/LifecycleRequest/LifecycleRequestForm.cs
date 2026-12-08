namespace HrPortal.Hr.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(LifecycleRequestRow), CheckNames = true)]
public class LifecycleRequestForm
{
    public int? EmployeeId { get; set; }
    public LifecycleRequestType? RequestType { get; set; }
    [HideOnInsert]
    public LifecycleRequestStatus? Status { get; set; }
    [HideOnInsert]
    public DateTime? RequestedOn { get; set; }
    [HideOnInsert]
    public DateTime? DecidedOn { get; set; }
    [HideOnInsert]
    public string? DecisionNote { get; set; }
}