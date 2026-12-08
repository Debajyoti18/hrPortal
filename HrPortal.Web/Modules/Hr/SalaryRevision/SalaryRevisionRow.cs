namespace HrPortal.Hr;

[ConnectionKey("Default"), Module("Hr"), TableName("SalaryRevisions")]
[DisplayText("Salary revision"), InstanceName("Salary revision")]
[ReadPermission(HrPermissions.Salary.Read)]
[ModifyPermission(HrPermissions.Salary.Manage)]
public sealed class SalaryRevisionRow : Row<SalaryRevisionRow.RowFields>, IIdRow, INameRow, IEmployeeOwnedRow
{
    const string jEmployee = nameof(jEmployee);

    [DisplayText("Salary Revision Id"), Identity, IdProperty]
    public int? SalaryRevisionId { get => fields.SalaryRevisionId[this]; set => fields.SalaryRevisionId[this] = value; }

    [DisplayText("Employee"), NotNull, ForeignKey(typeof(EmployeeRow)), LeftJoin(jEmployee), TextualField(nameof(EmployeeCode))]
    [LookupEditor(typeof(EmployeeRow), Async = true)]
    public int? EmployeeId { get => fields.EmployeeId[this]; set => fields.EmployeeId[this] = value; }

    [DisplayText("Effective date"), NotNull]
    public DateTime? EffectiveDate { get => fields.EffectiveDate[this]; set => fields.EffectiveDate[this] = value; }

    [DisplayText("Annual CTC"), Size(18), Scale(2), NotNull]
    public decimal? AnnualCtc { get => fields.AnnualCtc[this]; set => fields.AnnualCtc[this] = value; }

    [DisplayText("Reason"), Size(500), NotNull, QuickSearch, NameProperty]
    public string? Reason { get => fields.Reason[this]; set => fields.Reason[this] = value; }

    [DisplayText("Employee code"), Expression($"{jEmployee}.[EmployeeCode]")]
    public string? EmployeeCode { get => fields.EmployeeCode[this]; set => fields.EmployeeCode[this] = value; }

    [Expression($"{jEmployee}.[UserId]"), MinSelectLevel(SelectLevel.Never)]
    public int? OwnerUserId { get => fields.OwnerUserId[this]; set => fields.OwnerUserId[this] = value; }

    Int32Field IEmployeeOwnedRow.OwnerUserIdField => fields.OwnerUserId;
    string IEmployeeOwnedRow.ManagePermission => HrPermissions.Salary.Manage;

    public class RowFields : RowFieldsBase
    {
        public Int32Field SalaryRevisionId = null!;
        public Int32Field EmployeeId = null!;
        public DateTimeField EffectiveDate = null!;
        public DecimalField AnnualCtc = null!;
        public StringField Reason = null!;

        public Int32Field OwnerUserId = null!;
        public StringField EmployeeCode = null!;
    }
}