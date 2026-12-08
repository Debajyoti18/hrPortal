namespace HrPortal.Hr;

[ConnectionKey("Default"), Module("Hr"), TableName("Employees")]
[DisplayText("Employees"), InstanceName("Employee")]
[ReadPermission(HrPermissions.Employees.Read)]
[ModifyPermission(HrPermissions.Employees.Manage)]
[LookupScript(Permission = HrPermissions.Employees.Manage)]
public sealed class EmployeeRow : Row<EmployeeRow.RowFields>, IIdRow, INameRow, IEmployeeOwnedRow
{
    const string jUser = nameof(jUser);

    [DisplayText("Employee Id"), Identity, IdProperty]
    public int? EmployeeId { get => fields.EmployeeId[this]; set => fields.EmployeeId[this] = value; }

    [DisplayText("User"), NotNull, ForeignKey(typeof(Administration.UserRow)), LeftJoin(jUser), TextualField(nameof(Username))]
    [LookupEditor(typeof(HrUserLookup), Async = true)]
    public int? UserId { get => fields.UserId[this]; set => fields.UserId[this] = value; }

    [DisplayText("Employee code"), Size(30), NotNull, QuickSearch, NameProperty]
    public string? EmployeeCode { get => fields.EmployeeCode[this]; set => fields.EmployeeCode[this] = value; }

    [DisplayText("Full name"), Size(120), LookupInclude, NotNull]
    public string? FullName { get => fields.FullName[this]; set => fields.FullName[this] = value; }

    [DisplayText("Designation"), Size(100), NotNull]
    public string? Designation { get => fields.Designation[this]; set => fields.Designation[this] = value; }

    [DisplayText("Department"), Size(100), NotNull]
    public string? Department { get => fields.Department[this]; set => fields.Department[this] = value; }

    [DisplayText("Join date"), NotNull]
    public DateTime? JoinDate { get => fields.JoinDate[this]; set => fields.JoinDate[this] = value; }

    [DisplayText("Stage"), NotNull, DefaultValue(EmployeeStage.Onboarding)]
    public EmployeeStage? Stage { get => fields.Stage[this]; set => fields.Stage[this] = value; }

    [DisplayText("Username"), Origin(jUser, nameof(Administration.UserRow.Username))]
    public string? Username { get => fields.Username[this]; set => fields.Username[this] = value; }

    Int32Field IEmployeeOwnedRow.OwnerUserIdField => fields.UserId;
    string IEmployeeOwnedRow.ManagePermission => HrPermissions.Employees.Manage;

    public class RowFields : RowFieldsBase
    {
        public Int32Field EmployeeId = null!;
        public Int32Field UserId = null!;
        public StringField EmployeeCode = null!;
        public StringField FullName = null!;
        public StringField Designation = null!;
        public StringField Department = null!;
        public DateTimeField JoinDate = null!;
        public EnumField<EmployeeStage> Stage = null!;

        public StringField Username = null!;
    }
}