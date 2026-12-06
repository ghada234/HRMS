using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "HangFire");

            migrationBuilder.CreateTable(
                name: "AggregatedCounter",
                schema: "HangFire",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<long>(type: "bigint", nullable: false),
                    ExpireAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_CounterAggregated", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "Calender",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Day = table.Column<int>(type: "int", nullable: false),
                    MonthName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsWeekEnd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calender", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Counter",
                schema: "HangFire",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ExpireAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_Counter", x => new { x.Key, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hash",
                schema: "HangFire",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Field = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_Hash", x => new { x.Key, x.Field });
                });

            migrationBuilder.CreateTable(
                name: "Job",
                schema: "HangFire",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateId = table.Column<long>(type: "bigint", nullable: true),
                    StateName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    InvocationData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Arguments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    ExpireAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_Job", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobQueue",
                schema: "HangFire",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Queue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    JobId = table.Column<long>(type: "bigint", nullable: false),
                    FetchedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_JobQueue", x => new { x.Queue, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "List",
                schema: "HangFire",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_List", x => new { x.Key, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "MenuItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NavigateURL = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Salary",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrencyType = table.Column<int>(type: "int", nullable: false),
                    TaxDeductions = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    AnnualGrossSalary = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    EstimatedMonthlySalary = table.Column<decimal>(type: "decimal(18,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salary", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schema",
                schema: "HangFire",
                columns: table => new
                {
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_Schema", x => x.Version);
                });

            migrationBuilder.CreateTable(
                name: "Server",
                schema: "HangFire",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastHeartbeat = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_Server", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Set",
                schema: "HangFire",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Score = table.Column<double>(type: "float", nullable: false),
                    ExpireAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_Set", x => new { x.Key, x.Value });
                });

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    MartialStatus = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    HomePhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfficePhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmergancyContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmergancyContactPersonMobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: true),
                    LastSignedIn = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeCountry",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobParameter",
                schema: "HangFire",
                columns: table => new
                {
                    JobId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_JobParameter", x => new { x.JobId, x.Name });
                    table.ForeignKey(
                        name: "FK_HangFire_JobParameter_Job",
                        column: x => x.JobId,
                        principalSchema: "HangFire",
                        principalTable: "Job",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "State",
                schema: "HangFire",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangFire_State", x => new { x.JobId, x.Id });
                    table.ForeignKey(
                        name: "FK_HangFire_State_Job",
                        column: x => x.JobId,
                        principalSchema: "HangFire",
                        principalTable: "Job",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SalaryDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    SalaryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalarySalaryDetails",
                        column: x => x.SalaryId,
                        principalTable: "Salary",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Achievement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Achievement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AchievementsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AchievementsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    CalenderId = table.Column<int>(type: "int", nullable: false),
                    SignIn = table.Column<DateTime>(type: "datetime", nullable: true),
                    SignInDescribtion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignInStatus = table.Column<int>(type: "int", nullable: true),
                    SignOut = table.Column<DateTime>(type: "datetime", nullable: true),
                    SignOutDescribtion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignOutStatus = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    SignOutDuration = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Calender_EmployeeCalender",
                        column: x => x.CalenderId,
                        principalTable: "Calender",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Calender_EmployeeEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Badges_Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToEmployeeId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Badges_Employee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Badges_EmployeeEmployee",
                        column: x => x.ToEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Badges_EmployeeEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Blogs_Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blogs_CategoryEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Bonus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bonus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BonusesEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BonusesEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Commission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommissionsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CommissionsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Complaint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromEmployeeId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Complaint", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplaintsEmployee",
                        column: x => x.FromEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ComplaintsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Deduction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deduction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeductionsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DeductionsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeExit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsConductedInterview = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeExit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeExitEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeExitEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeOfTheMonth",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToEmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeOfTheMonth", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeOfTheMonthEmployee",
                        column: x => x.ToEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeOfTheMonthEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JobTitle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobTitleEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Loan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoansEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoansEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Memo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromEmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemoEmployee",
                        column: x => x.FromEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MemoEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Message",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Message1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromEMployeeId = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    ToEmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessagesEmployee",
                        column: x => x.FromEMployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MessagesEmployee1",
                        column: x => x.ToEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "News_Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_News_CategoryEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromEmpoyeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationsEmployee",
                        column: x => x.FromEmpoyeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CanView = table.Column<bool>(type: "bit", nullable: false),
                    CanInsert = table.Column<bool>(type: "bit", nullable: false),
                    CanEdit = table.Column<bool>(type: "bit", nullable: false),
                    CanDelete = table.Column<bool>(type: "bit", nullable: false),
                    MenuItemsId = table.Column<int>(type: "int", nullable: false),
                    ToEmployeeId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermissionEmployee",
                        column: x => x.ToEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PermissionEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PermissionMenuItems",
                        column: x => x.MenuItemsId,
                        principalTable: "MenuItem",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Project",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ProjectDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactTele = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Project", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectsEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Promotion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PromotionsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Resignation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoticeDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ResignationsDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resignation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResignationsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ResignationsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SalaryPayslip",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    TotalSalary = table.Column<decimal>(type: "decimal(18,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryPayslip", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalaryPayslipsLogEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SalaryPayslipsLogEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Station",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Information = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Place = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Station", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StationsEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Termination",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Termination", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerminationEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TimeSheet_Phase",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeSheet_Phase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeSheet_PhaseEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Warning",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warning", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarningEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Blog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Blogs_CategoryId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    DisLikeCount = table.Column<int>(type: "int", nullable: false),
                    LikeCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlogsBlogs_Category",
                        column: x => x.Blogs_CategoryId,
                        principalTable: "Blogs_Category",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BlogsEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee_Compilaints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ComplaintsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee_Compilaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplaintsEmployee_Compilaints",
                        column: x => x.ComplaintsId,
                        principalTable: "Complaint",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employee_CompilaintsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee_JobTitle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobTitleId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee_JobTitle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employee_JobTitle_Employee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employee_JobTitle_JobTitle",
                        column: x => x.JobTitleId,
                        principalTable: "JobTitle",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee_Memo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    MemoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee_Memo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employee_MemoEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employee_MemoMemo",
                        column: x => x.MemoId,
                        principalTable: "Memo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "News_Item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Header = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Breif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    News_CategoryId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News_Item", x => x.Id);
                    table.ForeignKey(
                        name: "FK_News_CategoryNews_Item",
                        column: x => x.News_CategoryId,
                        principalTable: "News_Category",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_News_ItemEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notifications_Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotificationsId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications_Employee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_EmployeeEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Notifications_EmployeeNotifications",
                        column: x => x.NotificationsId,
                        principalTable: "Notification",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Assignment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectsId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Priorty = table.Column<int>(type: "int", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    FromEmployee = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssignmentEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssignmentEmployee1",
                        column: x => x.FromEmployee,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssignmentProjects",
                        column: x => x.ProjectsId,
                        principalTable: "Project",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee_Project",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectsId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee_Project", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeEmployee_Project",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employee_ProjectProjects",
                        column: x => x.ProjectsId,
                        principalTable: "Project",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SalaryItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    SalaryPayslipsId = table.Column<int>(type: "int", nullable: false),
                    HRModule = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalaryPayslipsLogSalaryItems",
                        column: x => x.SalaryPayslipsId,
                        principalTable: "SalaryPayslip",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Information = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    Place = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StationsId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepartmentEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DepartmentStations",
                        column: x => x.StationsId,
                        principalTable: "Station",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee_Termination",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    TerminationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee_Termination", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employee_TerminationEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TerminationEmployee_Termination",
                        column: x => x.TerminationId,
                        principalTable: "Termination",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TimeSheet_Record",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequiredTimeInMinuts = table.Column<int>(type: "int", nullable: false),
                    TimeSheet_PhaseId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ProjectsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeSheet_Record", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeSheet_RecordEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimeSheet_RecordProjects",
                        column: x => x.ProjectsId,
                        principalTable: "Project",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimeSheet_RecordTimeSheet_Phase",
                        column: x => x.TimeSheet_PhaseId,
                        principalTable: "TimeSheet_Phase",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employee_Warning",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    WarningId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee_Warning", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employee_WarningEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employee_WarningWarning",
                        column: x => x.WarningId,
                        principalTable: "Warning",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Blogs_Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LikeCount = table.Column<int>(type: "int", nullable: false),
                    BlogsId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    DisLikeCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlogsBlogs_Comments",
                        column: x => x.BlogsId,
                        principalTable: "Blog",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Blogs_CommentsEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Blogs_Photos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BlogsId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs_Photos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlogsPhotos",
                        column: x => x.BlogsId,
                        principalTable: "Blog",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Blogs_PhotosEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Blogs_Videos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime", nullable: true),
                    BlogsId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs_Videos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blogs_VideosEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VideosBlogs",
                        column: x => x.BlogsId,
                        principalTable: "Blog",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Assigment_Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AssignmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assigment_Employee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assigment_EmployeeEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssignmentAssigment_Employee",
                        column: x => x.AssignmentId,
                        principalTable: "Assignment",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Contract",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ContractTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContractDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    JobTitleId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    StationsId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    IsLastContract = table.Column<bool>(type: "bit", nullable: false),
                    Salary_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contract", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractDepartment",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractJobTitle",
                        column: x => x.JobTitleId,
                        principalTable: "JobTitle",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractSalary",
                        column: x => x.Salary_Id,
                        principalTable: "Salary",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractStations",
                        column: x => x.StationsId,
                        principalTable: "Station",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeContract",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Recruitment_Jobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StationsId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    JobTitleId = table.Column<int>(type: "int", nullable: false),
                    NoOfPositions = table.Column<int>(type: "int", nullable: false),
                    SalaryFrom = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    SalaryTo = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recruitment_Jobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Careers_JobsDepartment",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Careers_JobsEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Careers_JobsJobTitle",
                        column: x => x.JobTitleId,
                        principalTable: "JobTitle",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Careers_JobsStations",
                        column: x => x.StationsId,
                        principalTable: "Station",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Transfeer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StationsId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    TransfeerDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Describtion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transfeer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransfeerDepartment",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransfeerEmployee",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransfeerEmployee1",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TransfeerStations",
                        column: x => x.StationsId,
                        principalTable: "Station",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Recruitment_Candidate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resume = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Recruitment_JobsId = table.Column<int>(type: "int", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recruitment_Candidate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Careers_CandidateEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Careers_JobsCareers_Candidate",
                        column: x => x.Recruitment_JobsId,
                        principalTable: "Recruitment_Jobs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Recruitment_Interviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InterviewDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AddedBy = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Recruitment_JobsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recruitment_Interviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Careers_InterviewsEmployee",
                        column: x => x.AddedBy,
                        principalTable: "Employee",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Careers_JobsCareers_Interviews",
                        column: x => x.Recruitment_JobsId,
                        principalTable: "Recruitment_Jobs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FK_AchievementsEmployee",
                table: "Achievement",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_AchievementsEmployee1",
                table: "Achievement",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_AggregatedCounter_ExpireAt",
                schema: "HangFire",
                table: "AggregatedCounter",
                column: "ExpireAt",
                filter: "([ExpireAt] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Assigment_EmployeeEmployee",
                table: "Assigment_Employee",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_AssignmentAssigment_Employee",
                table: "Assigment_Employee",
                column: "AssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_AssignmentEmployee",
                table: "Assignment",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_AssignmentEmployee1",
                table: "Assignment",
                column: "FromEmployee");

            migrationBuilder.CreateIndex(
                name: "IX_FK_AssignmentProjects",
                table: "Assignment",
                column: "ProjectsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Calender_EmployeeCalender",
                table: "Attendance",
                column: "CalenderId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Calender_EmployeeEmployee",
                table: "Attendance",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Badges_EmployeeEmployee",
                table: "Badges_Employee",
                column: "ToEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Badges_EmployeeEmployee1",
                table: "Badges_Employee",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_BlogsBlogs_Category",
                table: "Blog",
                column: "Blogs_CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_BlogsEmployee1",
                table: "Blog",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Blogs_CategoryEmployee",
                table: "Blogs_Category",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Blogs_CommentsEmployee",
                table: "Blogs_Comments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_BlogsBlogs_Comments",
                table: "Blogs_Comments",
                column: "BlogsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Blogs_PhotosEmployee",
                table: "Blogs_Photos",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_BlogsPhotos",
                table: "Blogs_Photos",
                column: "BlogsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Blogs_VideosEmployee",
                table: "Blogs_Videos",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_VideosBlogs",
                table: "Blogs_Videos",
                column: "BlogsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_BonusesEmployee",
                table: "Bonus",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_BonusesEmployee1",
                table: "Bonus",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_CommissionsEmployee",
                table: "Commission",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_CommissionsEmployee1",
                table: "Commission",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ComplaintsEmployee",
                table: "Complaint",
                column: "FromEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ComplaintsEmployee1",
                table: "Complaint",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ContractDepartment",
                table: "Contract",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ContractEmployee",
                table: "Contract",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ContractJobTitle",
                table: "Contract",
                column: "JobTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ContractSalary",
                table: "Contract",
                column: "Salary_Id");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ContractStations",
                table: "Contract",
                column: "StationsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeContract",
                table: "Contract",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_DeductionsEmployee",
                table: "Deduction",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_DeductionsEmployee1",
                table: "Deduction",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_DepartmentEmployee1",
                table: "Department",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_DepartmentStations",
                table: "Department",
                column: "StationsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeCountry",
                table: "Employee",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeEmployee",
                table: "Employee",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ComplaintsEmployee_Compilaints",
                table: "Employee_Compilaints",
                column: "ComplaintsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_CompilaintsEmployee",
                table: "Employee_Compilaints",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_JobTitle_EmployeeId",
                table: "Employee_JobTitle",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_JobTitle_JobTitleId",
                table: "Employee_JobTitle",
                column: "JobTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_MemoEmployee",
                table: "Employee_Memo",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_MemoMemo",
                table: "Employee_Memo",
                column: "MemoId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_ProjectProjects",
                table: "Employee_Project",
                column: "ProjectsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeEmployee_Project",
                table: "Employee_Project",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_TerminationEmployee",
                table: "Employee_Termination",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TerminationEmployee_Termination",
                table: "Employee_Termination",
                column: "TerminationId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_WarningEmployee",
                table: "Employee_Warning",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Employee_WarningWarning",
                table: "Employee_Warning",
                column: "WarningId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeExitEmployee",
                table: "EmployeeExit",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeExitEmployee1",
                table: "EmployeeExit",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeOfTheMonthEmployee",
                table: "EmployeeOfTheMonth",
                column: "ToEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_EmployeeOfTheMonthEmployee1",
                table: "EmployeeOfTheMonth",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_Hash_ExpireAt",
                schema: "HangFire",
                table: "Hash",
                column: "ExpireAt",
                filter: "([ExpireAt] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_Job_ExpireAt",
                schema: "HangFire",
                table: "Job",
                column: "ExpireAt",
                filter: "([ExpireAt] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_Job_StateName",
                schema: "HangFire",
                table: "Job",
                column: "StateName",
                filter: "([StateName] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_FK_JobTitleEmployee",
                table: "JobTitle",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_List_ExpireAt",
                schema: "HangFire",
                table: "List",
                column: "ExpireAt",
                filter: "([ExpireAt] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_FK_LoansEmployee",
                table: "Loan",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_LoansEmployee1",
                table: "Loan",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_MemoEmployee",
                table: "Memo",
                column: "FromEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_MemoEmployee1",
                table: "Memo",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_MessagesEmployee",
                table: "Message",
                column: "FromEMployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_MessagesEmployee1",
                table: "Message",
                column: "ToEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_News_CategoryEmployee",
                table: "News_Category",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_News_CategoryNews_Item",
                table: "News_Item",
                column: "News_CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_News_ItemEmployee",
                table: "News_Item",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_NotificationsEmployee",
                table: "Notification",
                column: "FromEmpoyeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Notifications_EmployeeEmployee",
                table: "Notifications_Employee",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Notifications_EmployeeNotifications",
                table: "Notifications_Employee",
                column: "NotificationsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_PermissionEmployee",
                table: "Permission",
                column: "ToEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_PermissionEmployee1",
                table: "Permission",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_PermissionMenuItems",
                table: "Permission",
                column: "MenuItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ProjectsEmployee",
                table: "Project",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_PromotionsEmployee",
                table: "Promotion",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_PromotionsEmployee1",
                table: "Promotion",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_CandidateEmployee",
                table: "Recruitment_Candidate",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_JobsCareers_Candidate",
                table: "Recruitment_Candidate",
                column: "Recruitment_JobsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_InterviewsEmployee",
                table: "Recruitment_Interviews",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_JobsCareers_Interviews",
                table: "Recruitment_Interviews",
                column: "Recruitment_JobsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_JobsDepartment",
                table: "Recruitment_Jobs",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_JobsEmployee",
                table: "Recruitment_Jobs",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_JobsJobTitle",
                table: "Recruitment_Jobs",
                column: "JobTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_Careers_JobsStations",
                table: "Recruitment_Jobs",
                column: "StationsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ResignationsEmployee",
                table: "Resignation",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_ResignationsEmployee1",
                table: "Resignation",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_SalarySalaryDetails",
                table: "SalaryDetail",
                column: "SalaryId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_SalaryPayslipsLogSalaryItems",
                table: "SalaryItem",
                column: "SalaryPayslipsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_SalaryPayslipsLogEmployee",
                table: "SalaryPayslip",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_SalaryPayslipsLogEmployee1",
                table: "SalaryPayslip",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_Server_LastHeartbeat",
                schema: "HangFire",
                table: "Server",
                column: "LastHeartbeat");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_Set_ExpireAt",
                schema: "HangFire",
                table: "Set",
                column: "ExpireAt",
                filter: "([ExpireAt] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_Set_Score",
                schema: "HangFire",
                table: "Set",
                columns: new[] { "Key", "Score" });

            migrationBuilder.CreateIndex(
                name: "IX_HangFire_State_CreatedAt",
                schema: "HangFire",
                table: "State",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_FK_StationsEmployee",
                table: "Station",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TerminationEmployee",
                table: "Termination",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TimeSheet_PhaseEmployee",
                table: "TimeSheet_Phase",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TimeSheet_RecordEmployee",
                table: "TimeSheet_Record",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TimeSheet_RecordProjects",
                table: "TimeSheet_Record",
                column: "ProjectsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TimeSheet_RecordTimeSheet_Phase",
                table: "TimeSheet_Record",
                column: "TimeSheet_PhaseId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TransfeerDepartment",
                table: "Transfeer",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TransfeerEmployee",
                table: "Transfeer",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TransfeerEmployee1",
                table: "Transfeer",
                column: "AddedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FK_TransfeerStations",
                table: "Transfeer",
                column: "StationsId");

            migrationBuilder.CreateIndex(
                name: "IX_FK_WarningEmployee",
                table: "Warning",
                column: "AddedBy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Achievement");

            migrationBuilder.DropTable(
                name: "AggregatedCounter",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "Assigment_Employee");

            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.DropTable(
                name: "Badges_Employee");

            migrationBuilder.DropTable(
                name: "Blogs_Comments");

            migrationBuilder.DropTable(
                name: "Blogs_Photos");

            migrationBuilder.DropTable(
                name: "Blogs_Videos");

            migrationBuilder.DropTable(
                name: "Bonus");

            migrationBuilder.DropTable(
                name: "Commission");

            migrationBuilder.DropTable(
                name: "Contract");

            migrationBuilder.DropTable(
                name: "Counter",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "Deduction");

            migrationBuilder.DropTable(
                name: "Employee_Compilaints");

            migrationBuilder.DropTable(
                name: "Employee_JobTitle");

            migrationBuilder.DropTable(
                name: "Employee_Memo");

            migrationBuilder.DropTable(
                name: "Employee_Project");

            migrationBuilder.DropTable(
                name: "Employee_Termination");

            migrationBuilder.DropTable(
                name: "Employee_Warning");

            migrationBuilder.DropTable(
                name: "EmployeeExit");

            migrationBuilder.DropTable(
                name: "EmployeeOfTheMonth");

            migrationBuilder.DropTable(
                name: "Hash",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "JobParameter",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "JobQueue",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "List",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "Loan");

            migrationBuilder.DropTable(
                name: "Message");

            migrationBuilder.DropTable(
                name: "News_Item");

            migrationBuilder.DropTable(
                name: "Notifications_Employee");

            migrationBuilder.DropTable(
                name: "Permission");

            migrationBuilder.DropTable(
                name: "Promotion");

            migrationBuilder.DropTable(
                name: "Recruitment_Candidate");

            migrationBuilder.DropTable(
                name: "Recruitment_Interviews");

            migrationBuilder.DropTable(
                name: "Resignation");

            migrationBuilder.DropTable(
                name: "SalaryDetail");

            migrationBuilder.DropTable(
                name: "SalaryItem");

            migrationBuilder.DropTable(
                name: "Schema",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "Server",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "Set",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "State",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "TimeSheet_Record");

            migrationBuilder.DropTable(
                name: "Transfeer");

            migrationBuilder.DropTable(
                name: "Assignment");

            migrationBuilder.DropTable(
                name: "Calender");

            migrationBuilder.DropTable(
                name: "Blog");

            migrationBuilder.DropTable(
                name: "Complaint");

            migrationBuilder.DropTable(
                name: "Memo");

            migrationBuilder.DropTable(
                name: "Termination");

            migrationBuilder.DropTable(
                name: "Warning");

            migrationBuilder.DropTable(
                name: "News_Category");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "MenuItem");

            migrationBuilder.DropTable(
                name: "Recruitment_Jobs");

            migrationBuilder.DropTable(
                name: "Salary");

            migrationBuilder.DropTable(
                name: "SalaryPayslip");

            migrationBuilder.DropTable(
                name: "Job",
                schema: "HangFire");

            migrationBuilder.DropTable(
                name: "TimeSheet_Phase");

            migrationBuilder.DropTable(
                name: "Project");

            migrationBuilder.DropTable(
                name: "Blogs_Category");

            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropTable(
                name: "JobTitle");

            migrationBuilder.DropTable(
                name: "Station");

            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.DropTable(
                name: "Country");
        }
    }
}
