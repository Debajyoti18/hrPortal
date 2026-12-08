namespace HrPortal.Hr.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(SalaryRevisionRow), CheckNames = true)]
public class SalaryRevisionColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight]
    public int? SalaryRevisionId { get; set; }
    public string? EmployeeCode { get; set; }
    [SortOrder(1, descending: true)]
    public DateTime? EffectiveDate { get; set; }
    public decimal? AnnualCtc { get; set; }
    [EditLink]
    public string? Reason { get; set; }
}