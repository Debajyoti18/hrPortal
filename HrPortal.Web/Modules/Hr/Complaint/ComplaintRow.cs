namespace HrPortal.Hr;

[ConnectionKey("Default"), Module("Hr"), TableName("Complaints")]
[DisplayText("Complaints"), InstanceName("Complaint")]
[ReadPermission(HrPermissions.Complaints.Read)]
[ModifyPermission(HrPermissions.Complaints.Manage)]
[InsertPermission(HrPermissions.Complaints.Create)]
public sealed class ComplaintRow : Row<ComplaintRow.RowFields>, IIdRow, INameRow, IEmployeeOwnedRow
{
    const string jEmployee = nameof(jEmployee);

    [DisplayText("Complaint id"), Identity, IdProperty]
    public int? ComplaintId { get => fields.ComplaintId[this]; set => fields.ComplaintId[this] = value; }

    [DisplayText("Employee"), NotNull, ForeignKey(typeof(EmployeeRow)), LeftJoin(jEmployee), TextualField(nameof(EmployeeCode)), Updatable(false)]
    [LookupEditor(typeof(EmployeeRow), Async = true)]
    public int? EmployeeId { get => fields.EmployeeId[this]; set => fields.EmployeeId[this] = value; }

    [DisplayText("Category"), Size(80), NotNull]
    public string? Category { get => fields.Category[this]; set => fields.Category[this] = value; }

    [DisplayText("Subject"), Size(160), NotNull, QuickSearch, NameProperty]
    public string? Subject { get => fields.Subject[this]; set => fields.Subject[this] = value; }

    [DisplayText("Details"), Size(2000), NotNull]
    public string? Details { get => fields.Details[this]; set => fields.Details[this] = value; }

    [DisplayText("Status"), NotNull, Insertable(false), Updatable(false)]
    public ComplaintStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayText("Created on"), NotNull, Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayText("Resolution note"), Size(1000), Insertable(false), Updatable(false)]
    public string? ResolutionNote { get => fields.ResolutionNote[this]; set => fields.ResolutionNote[this] = value; }

    [DisplayText("Employee code"), Expression($"{jEmployee}.[EmployeeCode]")]
    public string? EmployeeCode { get => fields.EmployeeCode[this]; set => fields.EmployeeCode[this] = value; }

    [Expression($"{jEmployee}.[UserId]"), MinSelectLevel(SelectLevel.Never)]
    public int? OwnerUserId { get => fields.OwnerUserId[this]; set => fields.OwnerUserId[this] = value; }

    Int32Field IEmployeeOwnedRow.OwnerUserIdField => fields.OwnerUserId;
    string IEmployeeOwnedRow.ManagePermission => HrPermissions.Complaints.Manage;

    public class RowFields : RowFieldsBase
    {
        public Int32Field ComplaintId = null!;
        public Int32Field EmployeeId = null!;
        public StringField Category = null!;
        public StringField Subject = null!;
        public StringField Details = null!;
        public EnumField<ComplaintStatus> Status = null!;
        public DateTimeField CreatedOn = null!;
        public StringField ResolutionNote = null!;

        public Int32Field OwnerUserId = null!;
        public StringField EmployeeCode = null!;
    }
}