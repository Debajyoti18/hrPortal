namespace HrPortal.Hr.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(ComplaintRow), CheckNames = true)]
public class ComplaintColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? ComplaintId { get; set; }
    public string? EmployeeCode { get; set; }
    public string? Category { get; set; }
    [EditLink]
    public string? Subject { get; set; }
    [QuickFilter]
    public ComplaintStatus? Status { get; set; }
    [SortOrder(1, descending: true)]
    public DateTime? CreatedOn { get; set; }
    public string? ResolutionNote { get; set; }
}