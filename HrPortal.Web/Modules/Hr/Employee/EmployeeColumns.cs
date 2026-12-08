namespace HrPortal.Hr.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(EmployeeRow), CheckNames = true)]
public class EmployeeColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? EmployeeId { get; set; }
    public string? Username { get; set; }
    [EditLink]
    public string? EmployeeCode { get; set; }
    public string? FullName { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public DateTime? JoinDate { get; set; }
    public EmployeeStage? Stage { get; set; }
}