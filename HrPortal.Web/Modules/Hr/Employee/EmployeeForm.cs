namespace HrPortal.Hr.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(EmployeeRow), CheckNames = true)]
public class EmployeeForm
{
    public int? UserId { get; set; }
    public string? EmployeeCode { get; set; }
    public string? FullName { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public DateTime? JoinDate { get; set; }
    public EmployeeStage? Stage { get; set; }
}