namespace HrPortal.Hr.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(SalaryRevisionRow), CheckNames = true)]
public class SalaryRevisionForm
{
    public int? EmployeeId { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public decimal? AnnualCtc { get; set; }
    public string? Reason { get; set; }
}