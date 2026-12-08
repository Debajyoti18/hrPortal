using FluentMigrator;

namespace HrPortal.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261208_1400)]
public sealed class DefaultDB_20261208_1400_HrTables : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("Employees")
            .WithColumn("EmployeeId").AsInt32().IdentityKey(this)
            .WithColumn("UserId").AsInt32().NotNullable().Unique("UQ_Employees_UserId")
                .ForeignKey("FK_Employees_Users", "Users", "UserId")
            .WithColumn("EmployeeCode").AsString(30).NotNullable().Unique("UQ_Employees_Code")
            .WithColumn("FullName").AsString(120).NotNullable()
            .WithColumn("Designation").AsString(100).NotNullable()
            .WithColumn("Department").AsString(100).NotNullable()
            .WithColumn("JoinDate").AsDate().NotNullable()
            .WithColumn("Stage").AsInt32().NotNullable().WithDefaultValue(0);

        Create.Table("SalaryRevisions")
            .WithColumn("SalaryRevisionId").AsInt32().IdentityKey(this)
            .WithColumn("EmployeeId").AsInt32().NotNullable()
                .ForeignKey("FK_SalaryRevisions_Employees", "Employees", "EmployeeId")
            .WithColumn("EffectiveDate").AsDate().NotNullable()
            .WithColumn("AnnualCtc").AsDecimal(18, 2).NotNullable()
            .WithColumn("Reason").AsString(500).NotNullable();

        Create.Index("IX_SalaryRevisions_Employee_Date").OnTable("SalaryRevisions")
            .OnColumn("EmployeeId").Ascending().OnColumn("EffectiveDate").Descending();

        Create.Table("LifecycleRequests")
            .WithColumn("RequestId").AsInt32().IdentityKey(this)
            .WithColumn("EmployeeId").AsInt32().NotNullable()
                .ForeignKey("FK_LifecycleRequests_Employees", "Employees", "EmployeeId")
            .WithColumn("RequestType").AsInt32().NotNullable()
            .WithColumn("Status").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("RequestedOn").AsDateTime().NotNullable()
            .WithColumn("DecidedOn").AsDateTime().Nullable()
            .WithColumn("DecisionNote").AsString(1000).Nullable();

        Create.Index("IX_LifecycleRequests_Employee_Status").OnTable("LifecycleRequests")
            .OnColumn("EmployeeId").Ascending().OnColumn("Status").Ascending();

        Create.Table("Complaints")
            .WithColumn("ComplaintId").AsInt32().IdentityKey(this)
            .WithColumn("EmployeeId").AsInt32().NotNullable()
                .ForeignKey("FK_Complaints_Employees", "Employees", "EmployeeId")
            .WithColumn("Category").AsString(80).NotNullable()
            .WithColumn("Subject").AsString(160).NotNullable()
            .WithColumn("Details").AsString(2000).NotNullable()
            .WithColumn("Status").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithColumn("ResolutionNote").AsString(1000).Nullable();

        Create.Index("IX_Complaints_Employee").OnTable("Complaints")
            .OnColumn("EmployeeId").Ascending();
    }
}
