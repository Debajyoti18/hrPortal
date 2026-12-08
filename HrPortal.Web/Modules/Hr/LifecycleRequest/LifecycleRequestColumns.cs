namespace HrPortal.Hr.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(LifecycleRequestRow), CheckNames = true)]
public class LifecycleRequestColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? RequestId { get; set; }
    public string? EmployeeCode { get; set; }
    [EditLink]
    public LifecycleRequestType? RequestType { get; set; }
    [QuickFilter]
    public LifecycleRequestStatus? Status { get; set; }
    [SortOrder(1, descending: true)]
    public DateTime? RequestedOn { get; set; }
    public DateTime? DecidedOn { get; set; }
    public string? DecisionNote { get; set; }
}