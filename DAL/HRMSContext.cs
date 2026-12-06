using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public partial class HRMSContext: DbContext
{
    public HRMSContext()
    {
    }

    public HRMSContext(DbContextOptions<HRMSContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Achievement> Achievements { get; set; }

    public virtual DbSet<AggregatedCounter> AggregatedCounters { get; set; }

    public virtual DbSet<AssigmentEmployee> AssigmentEmployees { get; set; }

    public virtual DbSet<Assignment> Assignments { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<Badges_Employee> BadgesEmployees { get; set; }

    public virtual DbSet<Blog> Blogs { get; set; }

    public virtual DbSet<BlogsCategory> BlogsCategories { get; set; }

    public virtual DbSet<BlogsComment> BlogsComments { get; set; }

    public virtual DbSet<BlogsPhoto> BlogsPhotos { get; set; }

    public virtual DbSet<BlogsVideo> BlogsVideos { get; set; }

    public virtual DbSet<Bonu> Bonus { get; set; }

    public virtual DbSet<Calender> Calenders { get; set; }

    public virtual DbSet<Commission> Commissions { get; set; }

    public virtual DbSet<Complaint> Complaints { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Counter> Counters { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Deduction> Deductions { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Employee_Compilaint> Employee_Compilaint { get; set; }

    public virtual DbSet<EmployeeExit> EmployeeExit { get; set; }

    public virtual DbSet<Employee_JobTitle> Employee_JobTitle { get; set; }

    public virtual DbSet<Employee_Memo> Employee_Memo { get; set; }

    public virtual DbSet<EmployeeOfTheMonth> EmployeeOfTheMonth { get; set; }

    public virtual DbSet<Employee_Project> Employee_Project { get; set; }

    public virtual DbSet<Employee_Termination> Employee_Termination { get; set; }

    public virtual DbSet<Employee_Warning> Employee_Warning { get; set; }

    public virtual DbSet<Hash> Hashes { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<JobParameter> JobParameters { get; set; }

    public virtual DbSet<JobQueue> JobQueues { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<List> Lists { get; set; }

    public virtual DbSet<Loan> Loans { get; set; }

    public virtual DbSet<Memo> Memos { get; set; }

    public virtual DbSet<MenuItem> MenuItems { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<NewsCategory> NewsCategories { get; set; }

    public virtual DbSet<NewsItem> NewsItems { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationsEmployee> NotificationsEmployees { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Promotion> Promotions { get; set; }

    public virtual DbSet<RecruitmentCandidate> RecruitmentCandidates { get; set; }

    public virtual DbSet<RecruitmentInterview> RecruitmentInterviews { get; set; }

    public virtual DbSet<RecruitmentJob> RecruitmentJobs { get; set; }

    public virtual DbSet<Resignation> Resignations { get; set; }

    public virtual DbSet<Salary> Salaries { get; set; }

    public virtual DbSet<SalaryDetail> SalaryDetails { get; set; }

    public virtual DbSet<SalaryItem> SalaryItems { get; set; }

    public virtual DbSet<SalaryPayslip> SalaryPayslips { get; set; }

    public virtual DbSet<Schema> Schemas { get; set; }

    public virtual DbSet<Server> Servers { get; set; }

    public virtual DbSet<Set> Sets { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Station> Stations { get; set; }

    public virtual DbSet<Termination> Terminations { get; set; }

    public virtual DbSet<TimeSheet_Phase> TimeSheetPhases { get; set; }

    public virtual DbSet<TimeSheet_Record> TimeSheetRecords { get; set; }

    public virtual DbSet<Transfeer> Transfeers { get; set; }

    public virtual DbSet<Warning> Warnings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Achievement>(entity =>
        {
            entity.ToTable("Achievement");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_AchievementsEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_AchievementsEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.AchievementAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AchievementsEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.AchievementEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AchievementsEmployee");
        });

        modelBuilder.Entity<AggregatedCounter>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("PK_HangFire_CounterAggregated");

            entity.ToTable("AggregatedCounter", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_AggregatedCounter_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<AssigmentEmployee>(entity =>
        {
            entity.ToTable("Assigment_Employee");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Assigment_EmployeeEmployee");

            entity.HasIndex(e => e.AssignmentId, "IX_FK_AssignmentAssigment_Employee");

            entity.HasOne(d => d.Assignment).WithMany(p => p.AssigmentEmployees)
                .HasForeignKey(d => d.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentAssigment_Employee");

            entity.HasOne(d => d.Employee).WithMany(p => p.AssigmentEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assigment_EmployeeEmployee");
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.ToTable("Assignment");

            entity.HasIndex(e => e.AddedBy, "IX_FK_AssignmentEmployee");

            entity.HasIndex(e => e.FromEmployee, "IX_FK_AssignmentEmployee1");

            entity.HasIndex(e => e.ProjectsId, "IX_FK_AssignmentProjects");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.AssignmentAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentEmployee");

            entity.HasOne(d => d.FromEmployeeNavigation).WithMany(p => p.AssignmentFromEmployeeNavigations)
                .HasForeignKey(d => d.FromEmployee)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentEmployee1");

            entity.HasOne(d => d.Projects).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.ProjectsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentProjects");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.ToTable("Attendance");

            entity.HasIndex(e => e.CalenderId, "IX_FK_Calender_EmployeeCalender");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Calender_EmployeeEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.SignIn).HasColumnType("datetime");
            entity.Property(e => e.SignOut).HasColumnType("datetime");

            entity.HasOne(d => d.Calender).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.CalenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Calender_EmployeeCalender");

            entity.HasOne(d => d.Employee).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Calender_EmployeeEmployee");
        });

        modelBuilder.Entity<Badges_Employee>(entity =>
        {
            entity.ToTable("Badges_Employee");

            entity.HasIndex(e => e.ToEmployeeId, "IX_FK_Badges_EmployeeEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Badges_EmployeeEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.BadgesEmployeeAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Badges_EmployeeEmployee1");

            entity.HasOne(d => d.ToEmployee).WithMany(p => p.BadgesEmployeeToEmployees)
                .HasForeignKey(d => d.ToEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Badges_EmployeeEmployee");
        });

        modelBuilder.Entity<Blog>(entity =>
        {
            entity.ToTable("Blog");

            entity.HasIndex(e => e.BlogsCategoryId, "IX_FK_BlogsBlogs_Category");

            entity.HasIndex(e => e.AddedBy, "IX_FK_BlogsEmployee1");

            entity.Property(e => e.BlogsCategoryId).HasColumnName("Blogs_CategoryId");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Blogs)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogsEmployee1");

            entity.HasOne(d => d.BlogsCategory).WithMany(p => p.Blogs)
                .HasForeignKey(d => d.BlogsCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogsBlogs_Category");
        });

        modelBuilder.Entity<BlogsCategory>(entity =>
        {
            entity.ToTable("Blogs_Category");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Blogs_CategoryEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.BlogsCategories)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Blogs_CategoryEmployee");
        });

        modelBuilder.Entity<BlogsComment>(entity =>
        {
            entity.ToTable("Blogs_Comments");

            entity.HasIndex(e => e.BlogsId, "IX_FK_BlogsBlogs_Comments");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Blogs_CommentsEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.Blogs).WithMany(p => p.BlogsComments)
                .HasForeignKey(d => d.BlogsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogsBlogs_Comments");

            entity.HasOne(d => d.Employee).WithMany(p => p.BlogsComments)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Blogs_CommentsEmployee");
        });

        modelBuilder.Entity<BlogsPhoto>(entity =>
        {
            entity.ToTable("Blogs_Photos");

            entity.HasIndex(e => e.BlogsId, "IX_FK_BlogsPhotos");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Blogs_PhotosEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.BlogsPhotos)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Blogs_PhotosEmployee");

            entity.HasOne(d => d.Blogs).WithMany(p => p.BlogsPhotos)
                .HasForeignKey(d => d.BlogsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BlogsPhotos");
        });

        modelBuilder.Entity<BlogsVideo>(entity =>
        {
            entity.ToTable("Blogs_Videos");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Blogs_VideosEmployee");

            entity.HasIndex(e => e.BlogsId, "IX_FK_VideosBlogs");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.BlogsVideos)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Blogs_VideosEmployee");

            entity.HasOne(d => d.Blogs).WithMany(p => p.BlogsVideos)
                .HasForeignKey(d => d.BlogsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VideosBlogs");
        });

        modelBuilder.Entity<Bonu>(entity =>
        {
            entity.HasIndex(e => e.EmployeeId, "IX_FK_BonusesEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_BonusesEmployee1");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.BonuAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusesEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.BonuEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusesEmployee");
        });

        modelBuilder.Entity<Calender>(entity =>
        {
            entity.ToTable("Calender");

            entity.Property(e => e.Date).HasColumnType("datetime");
        });

        modelBuilder.Entity<Commission>(entity =>
        {
            entity.ToTable("Commission");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_CommissionsEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_CommissionsEmployee1");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.CommissionAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CommissionsEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.CommissionEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CommissionsEmployee");
        });

        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.ToTable("Complaint");

            entity.HasIndex(e => e.FromEmployeeId, "IX_FK_ComplaintsEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_ComplaintsEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.ComplaintAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplaintsEmployee1");

            entity.HasOne(d => d.FromEmployee).WithMany(p => p.ComplaintFromEmployees)
                .HasForeignKey(d => d.FromEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplaintsEmployee");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.ToTable("Contract");

            entity.HasIndex(e => e.DepartmentId, "IX_FK_ContractDepartment");

            entity.HasIndex(e => e.AddedBy, "IX_FK_ContractEmployee");

            entity.HasIndex(e => e.JobTitleId, "IX_FK_ContractJobTitle");

            entity.HasIndex(e => e.SalaryId, "IX_FK_ContractSalary");

            entity.HasIndex(e => e.StationsId, "IX_FK_ContractStations");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_EmployeeContract");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.HireDate).HasColumnType("datetime");
            entity.Property(e => e.SalaryId).HasColumnName("Salary_Id");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.ContractAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractEmployee");

            entity.HasOne(d => d.Department).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractDepartment");

            entity.HasOne(d => d.Employee).WithMany(p => p.ContractEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeContract");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractJobTitle");

            entity.HasOne(d => d.Salary).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.SalaryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractSalary");

            entity.HasOne(d => d.Stations).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.StationsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContractStations");
        });

        modelBuilder.Entity<Counter>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_Counter");

            entity.ToTable("Counter", "HangFire");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Country");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Deduction>(entity =>
        {
            entity.ToTable("Deduction");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_DeductionsEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_DeductionsEmployee1");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.DeductionAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeductionsEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.DeductionEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeductionsEmployee");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.HasIndex(e => e.AddedBy, "IX_FK_DepartmentEmployee1");

            entity.HasIndex(e => e.StationsId, "IX_FK_DepartmentStations");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Departments)
                .HasForeignKey(d => d.AddedBy)
                .HasConstraintName("FK_DepartmentEmployee1");

            entity.HasOne(d => d.Stations).WithMany(p => p.Departments)
                .HasForeignKey(d => d.StationsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DepartmentStations");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee");

            entity.HasIndex(e => e.CountryId, "IX_FK_EmployeeCountry");

            entity.HasIndex(e => e.AddedBy, "IX_FK_EmployeeEmployee");

            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.LastSignedIn).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.InverseAddedByNavigation)
                .HasForeignKey(d => d.AddedBy)
                .HasConstraintName("FK_EmployeeEmployee");

            entity.HasOne(d => d.Country).WithMany(p => p.Employees)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeCountry");
        });

        modelBuilder.Entity<Employee_Compilaint>(entity =>
        {
            entity.ToTable("Employee_Compilaints");

            entity.HasIndex(e => e.ComplaintsId, "IX_FK_ComplaintsEmployee_Compilaints");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Employee_CompilaintsEmployee");

            entity.HasOne(d => d.Complaints).WithMany(p => p.EmployeeCompilaints)
                .HasForeignKey(d => d.ComplaintsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComplaintsEmployee_Compilaints");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeCompilaints)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_CompilaintsEmployee");
        });

        modelBuilder.Entity<EmployeeExit>(entity =>
        {
            entity.ToTable("EmployeeExit");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_EmployeeExitEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_EmployeeExitEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.EmployeeExitAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeExitEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeExitEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeExitEmployee");
        });

        modelBuilder.Entity<Employee_JobTitle>(entity =>
        {
            entity.ToTable("Employee_JobTitle");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeJobTitles)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_JobTitle_Employee");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.EmployeeJobTitles)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_JobTitle_JobTitle");
        });

        modelBuilder.Entity<Employee_Memo>(entity =>
        {
            entity.ToTable("Employee_Memo");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Employee_MemoEmployee");

            entity.HasIndex(e => e.MemoId, "IX_FK_Employee_MemoMemo");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeMemos)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_MemoEmployee");

            entity.HasOne(d => d.Memo).WithMany(p => p.EmployeeMemos)
                .HasForeignKey(d => d.MemoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_MemoMemo");
        });

        modelBuilder.Entity<EmployeeOfTheMonth>(entity =>
        {
            entity.ToTable("EmployeeOfTheMonth");

            entity.HasIndex(e => e.ToEmployeeId, "IX_FK_EmployeeOfTheMonthEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_EmployeeOfTheMonthEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.EmployeeOfTheMonthAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeOfTheMonthEmployee1");

            entity.HasOne(d => d.ToEmployee).WithMany(p => p.EmployeeOfTheMonthToEmployees)
                .HasForeignKey(d => d.ToEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeOfTheMonthEmployee");
        });

        modelBuilder.Entity<Employee_Project>(entity =>
        {
            entity.ToTable("Employee_Project");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_EmployeeEmployee_Project");

            entity.HasIndex(e => e.ProjectsId, "IX_FK_Employee_ProjectProjects");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeProjects)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEmployee_Project");

            entity.HasOne(d => d.Projects).WithMany(p => p.EmployeeProjects)
                .HasForeignKey(d => d.ProjectsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_ProjectProjects");
        });

        modelBuilder.Entity<Employee_Termination>(entity =>
        {
            entity.ToTable("Employee_Termination");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Employee_TerminationEmployee");

            entity.HasIndex(e => e.TerminationId, "IX_FK_TerminationEmployee_Termination");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeTerminations)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_TerminationEmployee");

            entity.HasOne(d => d.Termination).WithMany(p => p.EmployeeTerminations)
                .HasForeignKey(d => d.TerminationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminationEmployee_Termination");
        });

        modelBuilder.Entity<Employee_Warning>(entity =>
        {
            entity.ToTable("Employee_Warning");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Employee_WarningEmployee");

            entity.HasIndex(e => e.WarningId, "IX_FK_Employee_WarningWarning");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeWarnings)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_WarningEmployee");

            entity.HasOne(d => d.Warning).WithMany(p => p.EmployeeWarnings)
                .HasForeignKey(d => d.WarningId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_WarningWarning");
        });

        modelBuilder.Entity<Hash>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Field }).HasName("PK_HangFire_Hash");

            entity.ToTable("Hash", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Hash_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Field).HasMaxLength(100);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Job");

            entity.ToTable("Job", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Job_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => e.StateName, "IX_HangFire_Job_StateName").HasFilter("([StateName] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
            entity.Property(e => e.StateName).HasMaxLength(20);
        });

        modelBuilder.Entity<JobParameter>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Name }).HasName("PK_HangFire_JobParameter");

            entity.ToTable("JobParameter", "HangFire");

            entity.Property(e => e.Name).HasMaxLength(40);

            entity.HasOne(d => d.Job).WithMany(p => p.JobParameters)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_JobParameter_Job");
        });

        modelBuilder.Entity<JobQueue>(entity =>
        {
            entity.HasKey(e => new { e.Queue, e.Id }).HasName("PK_HangFire_JobQueue");

            entity.ToTable("JobQueue", "HangFire");

            entity.Property(e => e.Queue).HasMaxLength(50);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.FetchedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.ToTable("JobTitle");

            entity.HasIndex(e => e.AddedBy, "IX_FK_JobTitleEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.JobTitles)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobTitleEmployee");
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_List");

            entity.ToTable("List", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_List_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable("Loan");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_LoansEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_LoansEmployee1");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.LoanAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoansEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.LoanEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoansEmployee");
        });

        modelBuilder.Entity<Memo>(entity =>
        {
            entity.ToTable("Memo");

            entity.HasIndex(e => e.FromEmployeeId, "IX_FK_MemoEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_MemoEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.MemoAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MemoEmployee1");

            entity.HasOne(d => d.FromEmployee).WithMany(p => p.MemoFromEmployees)
                .HasForeignKey(d => d.FromEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MemoEmployee");
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.ToTable("MenuItem");

            entity.Property(e => e.NavigateUrl).HasColumnName("NavigateURL");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.ToTable("Message");

            entity.HasIndex(e => e.FromEmployeeId, "IX_FK_MessagesEmployee");

            entity.HasIndex(e => e.ToEmployeeId, "IX_FK_MessagesEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.FromEmployeeId).HasColumnName("FromEMployeeId");

            entity.HasOne(d => d.FromEmployee).WithMany(p => p.MessageFromEmployees)
                .HasForeignKey(d => d.FromEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MessagesEmployee");

            entity.HasOne(d => d.ToEmployee).WithMany(p => p.MessageToEmployees)
                .HasForeignKey(d => d.ToEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MessagesEmployee1");
        });

        modelBuilder.Entity<NewsCategory>(entity =>
        {
            entity.ToTable("News_Category");

            entity.HasIndex(e => e.AddedBy, "IX_FK_News_CategoryEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.NewsCategories)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_News_CategoryEmployee");
        });

        modelBuilder.Entity<NewsItem>(entity =>
        {
            entity.ToTable("News_Item");

            entity.HasIndex(e => e.NewsCategoryId, "IX_FK_News_CategoryNews_Item");

            entity.HasIndex(e => e.AddedBy, "IX_FK_News_ItemEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.NewsCategoryId).HasColumnName("News_CategoryId");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.NewsItems)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_News_ItemEmployee");

            entity.HasOne(d => d.NewsCategory).WithMany(p => p.NewsItems)
                .HasForeignKey(d => d.NewsCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_News_CategoryNews_Item");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.HasIndex(e => e.FromEmpoyeeId, "IX_FK_NotificationsEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.FromEmpoyee).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.FromEmpoyeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NotificationsEmployee");
        });

        modelBuilder.Entity<NotificationsEmployee>(entity =>
        {
            entity.ToTable("Notifications_Employee");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_Notifications_EmployeeEmployee");

            entity.HasIndex(e => e.NotificationsId, "IX_FK_Notifications_EmployeeNotifications");

            entity.HasOne(d => d.Employee).WithMany(p => p.NotificationsEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_EmployeeEmployee");

            entity.HasOne(d => d.Notifications).WithMany(p => p.NotificationsEmployees)
                .HasForeignKey(d => d.NotificationsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_EmployeeNotifications");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permission");

            entity.HasIndex(e => e.ToEmployeeId, "IX_FK_PermissionEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_PermissionEmployee1");

            entity.HasIndex(e => e.MenuItemsId, "IX_FK_PermissionMenuItems");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.PermissionAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PermissionEmployee1");

            entity.HasOne(d => d.MenuItems).WithMany(p => p.Permissions)
                .HasForeignKey(d => d.MenuItemsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PermissionMenuItems");

            entity.HasOne(d => d.ToEmployee).WithMany(p => p.PermissionToEmployees)
                .HasForeignKey(d => d.ToEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PermissionEmployee");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Project");

            entity.HasIndex(e => e.AddedBy, "IX_FK_ProjectsEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProjectsEmployee");
        });

        modelBuilder.Entity<Promotion>(entity =>
        {
            entity.ToTable("Promotion");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_PromotionsEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_PromotionsEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.PromotionAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionsEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.PromotionEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromotionsEmployee");
        });

        modelBuilder.Entity<RecruitmentCandidate>(entity =>
        {
            entity.ToTable("Recruitment_Candidate");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Careers_CandidateEmployee");

            entity.HasIndex(e => e.RecruitmentJobsId, "IX_FK_Careers_JobsCareers_Candidate");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.RecruitmentJobsId).HasColumnName("Recruitment_JobsId");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.RecruitmentCandidates)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_CandidateEmployee");

            entity.HasOne(d => d.RecruitmentJobs).WithMany(p => p.RecruitmentCandidates)
                .HasForeignKey(d => d.RecruitmentJobsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_JobsCareers_Candidate");
        });

        modelBuilder.Entity<RecruitmentInterview>(entity =>
        {
            entity.ToTable("Recruitment_Interviews");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Careers_InterviewsEmployee");

            entity.HasIndex(e => e.RecruitmentJobsId, "IX_FK_Careers_JobsCareers_Interviews");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.InterviewDate).HasColumnType("datetime");
            entity.Property(e => e.RecruitmentJobsId).HasColumnName("Recruitment_JobsId");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.RecruitmentInterviews)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_InterviewsEmployee");

            entity.HasOne(d => d.RecruitmentJobs).WithMany(p => p.RecruitmentInterviews)
                .HasForeignKey(d => d.RecruitmentJobsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_JobsCareers_Interviews");
        });

        modelBuilder.Entity<RecruitmentJob>(entity =>
        {
            entity.ToTable("Recruitment_Jobs");

            entity.HasIndex(e => e.DepartmentId, "IX_FK_Careers_JobsDepartment");

            entity.HasIndex(e => e.AddedBy, "IX_FK_Careers_JobsEmployee");

            entity.HasIndex(e => e.JobTitleId, "IX_FK_Careers_JobsJobTitle");

            entity.HasIndex(e => e.StationsId, "IX_FK_Careers_JobsStations");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.SalaryFrom).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.SalaryTo).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.RecruitmentJobs)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_JobsEmployee");

            entity.HasOne(d => d.Department).WithMany(p => p.RecruitmentJobs)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_JobsDepartment");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.RecruitmentJobs)
                .HasForeignKey(d => d.JobTitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_JobsJobTitle");

            entity.HasOne(d => d.Stations).WithMany(p => p.RecruitmentJobs)
                .HasForeignKey(d => d.StationsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Careers_JobsStations");
        });

        modelBuilder.Entity<Resignation>(entity =>
        {
            entity.ToTable("Resignation");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_ResignationsEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_ResignationsEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.NoticeDate).HasColumnType("datetime");
            entity.Property(e => e.ResignationsDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.ResignationAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResignationsEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.ResignationEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResignationsEmployee");
        });

        modelBuilder.Entity<Salary>(entity =>
        {
            entity.ToTable("Salary");

            entity.Property(e => e.AnnualGrossSalary).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.EstimatedMonthlySalary).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TaxDeductions).HasColumnType("decimal(18, 0)");
        });

        modelBuilder.Entity<SalaryDetail>(entity =>
        {
            entity.ToTable("SalaryDetail");

            entity.HasIndex(e => e.SalaryId, "IX_FK_SalarySalaryDetails");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.Salary).WithMany(p => p.SalaryDetails)
                .HasForeignKey(d => d.SalaryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalarySalaryDetails");
        });

        modelBuilder.Entity<SalaryItem>(entity =>
        {
            entity.ToTable("SalaryItem");

            entity.HasIndex(e => e.SalaryPayslipsId, "IX_FK_SalaryPayslipsLogSalaryItems");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Hrmodule).HasColumnName("HRModule");

            entity.HasOne(d => d.SalaryPayslips).WithMany(p => p.SalaryItems)
                .HasForeignKey(d => d.SalaryPayslipsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPayslipsLogSalaryItems");
        });

        modelBuilder.Entity<SalaryPayslip>(entity =>
        {
            entity.ToTable("SalaryPayslip");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_SalaryPayslipsLogEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_SalaryPayslipsLogEmployee1");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.TotalSalary).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.SalaryPayslipAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPayslipsLogEmployee1");

            entity.HasOne(d => d.Employee).WithMany(p => p.SalaryPayslipEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalaryPayslipsLogEmployee");
        });

        modelBuilder.Entity<Schema>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("PK_HangFire_Schema");

            entity.ToTable("Schema", "HangFire");

            entity.Property(e => e.Version).ValueGeneratedNever();
        });

        modelBuilder.Entity<Server>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Server");

            entity.ToTable("Server", "HangFire");

            entity.HasIndex(e => e.LastHeartbeat, "IX_HangFire_Server_LastHeartbeat");

            entity.Property(e => e.Id).HasMaxLength(200);
            entity.Property(e => e.LastHeartbeat).HasColumnType("datetime");
        });

        modelBuilder.Entity<Set>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Value }).HasName("PK_HangFire_Set");

            entity.ToTable("Set", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Set_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => new { e.Key, e.Score }, "IX_HangFire_Set_Score");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(256);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Id }).HasName("PK_HangFire_State");

            entity.ToTable("State", "HangFire");

            entity.HasIndex(e => e.CreatedAt, "IX_HangFire_State_CreatedAt");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(20);
            entity.Property(e => e.Reason).HasMaxLength(100);

            entity.HasOne(d => d.Job).WithMany(p => p.States)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_State_Job");
        });

        modelBuilder.Entity<Station>(entity =>
        {
            entity.ToTable("Station");

            entity.HasIndex(e => e.AddedBy, "IX_FK_StationsEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Stations)
                .HasForeignKey(d => d.AddedBy)
                .HasConstraintName("FK_StationsEmployee");
        });

        modelBuilder.Entity<Termination>(entity =>
        {
            entity.ToTable("Termination");

            entity.HasIndex(e => e.AddedBy, "IX_FK_TerminationEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Terminations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminationEmployee");
        });

        modelBuilder.Entity<TimeSheet_Phase>(entity =>
        {
            entity.ToTable("TimeSheet_Phase");

            entity.HasIndex(e => e.AddedBy, "IX_FK_TimeSheet_PhaseEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.TimeSheetPhases)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSheet_PhaseEmployee");
        });

        modelBuilder.Entity<TimeSheet_Record>(entity =>
        {
            entity.ToTable("TimeSheet_Record");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_TimeSheet_RecordEmployee");

            entity.HasIndex(e => e.ProjectsId, "IX_FK_TimeSheet_RecordProjects");

            entity.HasIndex(e => e.TimeSheetPhaseId, "IX_FK_TimeSheet_RecordTimeSheet_Phase");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.TimeSheetPhaseId).HasColumnName("TimeSheet_PhaseId");

            entity.HasOne(d => d.Employee).WithMany(p => p.TimeSheetRecords)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSheet_RecordEmployee");

            entity.HasOne(d => d.Projects).WithMany(p => p.TimeSheetRecords)
                .HasForeignKey(d => d.ProjectsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSheet_RecordProjects");

            entity.HasOne(d => d.TimeSheetPhase).WithMany(p => p.TimeSheetRecords)
                .HasForeignKey(d => d.TimeSheetPhaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSheet_RecordTimeSheet_Phase");
        });

        modelBuilder.Entity<Transfeer>(entity =>
        {
            entity.ToTable("Transfeer");

            entity.HasIndex(e => e.DepartmentId, "IX_FK_TransfeerDepartment");

            entity.HasIndex(e => e.EmployeeId, "IX_FK_TransfeerEmployee");

            entity.HasIndex(e => e.AddedBy, "IX_FK_TransfeerEmployee1");

            entity.HasIndex(e => e.StationsId, "IX_FK_TransfeerStations");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.TransfeerDate).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.TransfeerAddedByNavigations)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransfeerEmployee1");

            entity.HasOne(d => d.Department).WithMany(p => p.Transfeers)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransfeerDepartment");

            entity.HasOne(d => d.Employee).WithMany(p => p.TransfeerEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransfeerEmployee");

            entity.HasOne(d => d.Stations).WithMany(p => p.Transfeers)
                .HasForeignKey(d => d.StationsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransfeerStations");
        });

        modelBuilder.Entity<Warning>(entity =>
        {
            entity.ToTable("Warning");

            entity.HasIndex(e => e.AddedBy, "IX_FK_WarningEmployee");

            entity.Property(e => e.CreationDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AddedByNavigation).WithMany(p => p.Warnings)
                .HasForeignKey(d => d.AddedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarningEmployee");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
