namespace HrPortal.Hr;

[ConnectionKey("Default"), Module("Hr"), TableName("LifecycleRequests")]
[DisplayText("Lifecycle request"), InstanceName("Lifecycle request")]
[ReadPermission(HrPermissions.Requests.Read)]
[ModifyPermission(HrPermissions.Requests.Manage)]
[InsertPermission(HrPermissions.Requests.Create)]
public sealed class LifecycleRequestRow : Row<LifecycleRequestRow.RowFields>, IIdRow, INameRow, IEmployeeOwnedRow
{
    const string jEmployee = nameof(jEmployee);

    [DisplayText("Request id"), Identity, IdProperty]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayText("Employee"), NotNull, ForeignKey(typeof(EmployeeRow)), LeftJoin(jEmployee), TextualField(nameof(EmployeeCode)), Updatable(false)]
    [LookupEditor(typeof(EmployeeRow), Async = true)]
    public int? EmployeeId { get => fields.EmployeeId[this]; set => fields.EmployeeId[this] = value; }

    [DisplayText("Request type"), NotNull, Updatable(false)]
    public LifecycleRequestType? RequestType { get => fields.RequestType[this]; set => fields.RequestType[this] = value; }

    [DisplayText("Status"), NotNull, Insertable(false), Updatable(false)]
    public LifecycleRequestStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayText("Requested on"), NotNull, Insertable(false), Updatable(false)]
    public DateTime? RequestedOn { get => fields.RequestedOn[this]; set => fields.RequestedOn[this] = value; }

    [DisplayText("Decided on"), Insertable(false), Updatable(false)]
    public DateTime? DecidedOn { get => fields.DecidedOn[this]; set => fields.DecidedOn[this] = value; }

    [DisplayText("Decision note"), Size(1000), QuickSearch, NameProperty, Insertable(false), Updatable(false)]
    public string? DecisionNote { get => fields.DecisionNote[this]; set => fields.DecisionNote[this] = value; }

    [DisplayText("Employee code"), Expression($"{jEmployee}.[EmployeeCode]")]
    public string? EmployeeCode { get => fields.EmployeeCode[this]; set => fields.EmployeeCode[this] = value; }

    [Expression($"{jEmployee}.[UserId]"), MinSelectLevel(SelectLevel.Never)]
    public int? OwnerUserId { get => fields.OwnerUserId[this]; set => fields.OwnerUserId[this] = value; }

    Int32Field IEmployeeOwnedRow.OwnerUserIdField => fields.OwnerUserId;
    string IEmployeeOwnedRow.ManagePermission => HrPermissions.Requests.Manage;

    public class RowFields : RowFieldsBase
    {
        public Int32Field RequestId = null!;
        public Int32Field EmployeeId = null!;
        public EnumField<LifecycleRequestType> RequestType = null!;
        public EnumField<LifecycleRequestStatus> Status = null!;
        public DateTimeField RequestedOn = null!;
        public DateTimeField DecidedOn = null!;
        public StringField DecisionNote = null!;

        public Int32Field OwnerUserId = null!;
        public StringField EmployeeCode = null!;
    }
}