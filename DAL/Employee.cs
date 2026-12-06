using System;
using System.Collections.Generic;

namespace DAL;

public partial class Employee
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime BirthDate { get; set; }

    public int Gender { get; set; }

    public int MartialStatus { get; set; }

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Province { get; set; } = null!;

    public int CountryId { get; set; }

    public string HomePhoneNumber { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;

    public string OfficePhoneNumber { get; set; } = null!;

    public string EmergancyContactPersonName { get; set; } = null!;

    public string EmergancyContactPersonMobile { get; set; } = null!;

    public string PhotoPath { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public int? AddedBy { get; set; }

    public DateTime? LastSignedIn { get; set; }

    public virtual ICollection<Achievement> AchievementAddedByNavigations { get; set; } = new List<Achievement>();

    public virtual ICollection<Achievement> AchievementEmployees { get; set; } = new List<Achievement>();

    public virtual Employee? AddedByNavigation { get; set; }

    public virtual ICollection<AssigmentEmployee> AssigmentEmployees { get; set; } = new List<AssigmentEmployee>();

    public virtual ICollection<Assignment> AssignmentAddedByNavigations { get; set; } = new List<Assignment>();

    public virtual ICollection<Assignment> AssignmentFromEmployeeNavigations { get; set; } = new List<Assignment>();

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Badges_Employee> BadgesEmployeeAddedByNavigations { get; set; } = new List<Badges_Employee>();

    public virtual ICollection<Badges_Employee> BadgesEmployeeToEmployees { get; set; } = new List<Badges_Employee>();

    public virtual ICollection<Blog> Blogs { get; set; } = new List<Blog>();

    public virtual ICollection<BlogsCategory> BlogsCategories { get; set; } = new List<BlogsCategory>();

    public virtual ICollection<BlogsComment> BlogsComments { get; set; } = new List<BlogsComment>();

    public virtual ICollection<BlogsPhoto> BlogsPhotos { get; set; } = new List<BlogsPhoto>();

    public virtual ICollection<BlogsVideo> BlogsVideos { get; set; } = new List<BlogsVideo>();

    public virtual ICollection<Bonu> BonuAddedByNavigations { get; set; } = new List<Bonu>();

    public virtual ICollection<Bonu> BonuEmployees { get; set; } = new List<Bonu>();

    public virtual ICollection<Commission> CommissionAddedByNavigations { get; set; } = new List<Commission>();

    public virtual ICollection<Commission> CommissionEmployees { get; set; } = new List<Commission>();

    public virtual ICollection<Complaint> ComplaintAddedByNavigations { get; set; } = new List<Complaint>();

    public virtual ICollection<Complaint> ComplaintFromEmployees { get; set; } = new List<Complaint>();

    public virtual ICollection<Contract> ContractAddedByNavigations { get; set; } = new List<Contract>();

    public virtual ICollection<Contract> ContractEmployees { get; set; } = new List<Contract>();

    public virtual Country Country { get; set; } = null!;

    public virtual ICollection<Deduction> DeductionAddedByNavigations { get; set; } = new List<Deduction>();

    public virtual ICollection<Deduction> DeductionEmployees { get; set; } = new List<Deduction>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<Employee_Compilaint> EmployeeCompilaints { get; set; } = new List<Employee_Compilaint>();

    public virtual ICollection<EmployeeExit> EmployeeExitAddedByNavigations { get; set; } = new List<EmployeeExit>();

    public virtual ICollection<EmployeeExit> EmployeeExitEmployees { get; set; } = new List<EmployeeExit>();

    public virtual ICollection<Employee_JobTitle> EmployeeJobTitles { get; set; } = new List<Employee_JobTitle>();

    public virtual ICollection<Employee_Memo> EmployeeMemos { get; set; } = new List<Employee_Memo>();

    public virtual ICollection<EmployeeOfTheMonth> EmployeeOfTheMonthAddedByNavigations { get; set; } = new List<EmployeeOfTheMonth>();

    public virtual ICollection<EmployeeOfTheMonth> EmployeeOfTheMonthToEmployees { get; set; } = new List<EmployeeOfTheMonth>();

    public virtual ICollection<Employee_Project> EmployeeProjects { get; set; } = new List<Employee_Project>();

    public virtual ICollection<Employee_Termination> EmployeeTerminations { get; set; } = new List<Employee_Termination>();

    public virtual ICollection<Employee_Warning> EmployeeWarnings { get; set; } = new List<Employee_Warning>();

    public virtual ICollection<Employee> InverseAddedByNavigation { get; set; } = new List<Employee>();

    public virtual ICollection<JobTitle> JobTitles { get; set; } = new List<JobTitle>();

    public virtual ICollection<Loan> LoanAddedByNavigations { get; set; } = new List<Loan>();

    public virtual ICollection<Loan> LoanEmployees { get; set; } = new List<Loan>();

    public virtual ICollection<Memo> MemoAddedByNavigations { get; set; } = new List<Memo>();

    public virtual ICollection<Memo> MemoFromEmployees { get; set; } = new List<Memo>();

    public virtual ICollection<Message> MessageFromEmployees { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageToEmployees { get; set; } = new List<Message>();

    public virtual ICollection<NewsCategory> NewsCategories { get; set; } = new List<NewsCategory>();

    public virtual ICollection<NewsItem> NewsItems { get; set; } = new List<NewsItem>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<NotificationsEmployee> NotificationsEmployees { get; set; } = new List<NotificationsEmployee>();

    public virtual ICollection<Permission> PermissionAddedByNavigations { get; set; } = new List<Permission>();

    public virtual ICollection<Permission> PermissionToEmployees { get; set; } = new List<Permission>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<Promotion> PromotionAddedByNavigations { get; set; } = new List<Promotion>();

    public virtual ICollection<Promotion> PromotionEmployees { get; set; } = new List<Promotion>();

    public virtual ICollection<RecruitmentCandidate> RecruitmentCandidates { get; set; } = new List<RecruitmentCandidate>();

    public virtual ICollection<RecruitmentInterview> RecruitmentInterviews { get; set; } = new List<RecruitmentInterview>();

    public virtual ICollection<RecruitmentJob> RecruitmentJobs { get; set; } = new List<RecruitmentJob>();

    public virtual ICollection<Resignation> ResignationAddedByNavigations { get; set; } = new List<Resignation>();

    public virtual ICollection<Resignation> ResignationEmployees { get; set; } = new List<Resignation>();

    public virtual ICollection<SalaryPayslip> SalaryPayslipAddedByNavigations { get; set; } = new List<SalaryPayslip>();

    public virtual ICollection<SalaryPayslip> SalaryPayslipEmployees { get; set; } = new List<SalaryPayslip>();

    public virtual ICollection<Station> Stations { get; set; } = new List<Station>();

    public virtual ICollection<Termination> Terminations { get; set; } = new List<Termination>();

    public virtual ICollection<TimeSheet_Phase> TimeSheetPhases { get; set; } = new List<TimeSheet_Phase>();

    public virtual ICollection<TimeSheet_Record> TimeSheetRecords { get; set; } = new List<TimeSheet_Record>();

    public virtual ICollection<Transfeer> TransfeerAddedByNavigations { get; set; } = new List<Transfeer>();

    public virtual ICollection<Transfeer> TransfeerEmployees { get; set; } = new List<Transfeer>();

    public virtual ICollection<Warning> Warnings { get; set; } = new List<Warning>();

 
}
