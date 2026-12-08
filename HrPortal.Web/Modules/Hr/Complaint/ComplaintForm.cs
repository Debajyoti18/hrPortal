namespace HrPortal.Hr.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(ComplaintRow), CheckNames = true)]
public class ComplaintForm
{
    public int? EmployeeId { get; set; }
    public string? Category { get; set; }
    public string? Subject { get; set; }
    [TextAreaEditor(Rows = 6)]
    public string? Details { get; set; }
    [HideOnInsert]
    public ComplaintStatus? Status { get; set; }
    [HideOnInsert]
    public DateTime? CreatedOn { get; set; }
    [HideOnInsert]
    public string? ResolutionNote { get; set; }
}