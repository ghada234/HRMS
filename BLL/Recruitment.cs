using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Recruitment
    {
        public class Candidate
        {
            public static void Insert(string Name, string Email, string Mobile, string Resume, int Careers_JobId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Recruitment_Candidate _NewCareers = new DAL.Recruitment_Candidate();

                _NewCareers.Name = Name;
                _NewCareers.Email = Email;
                _NewCareers.Mobile = Mobile;
                _NewCareers.Resume = Resume;
                _NewCareers.Recruitment_JobsId = Careers_JobId;
                _NewCareers.CreationDate = DateTime.Now;
                _NewCareers.AddedBy = Shared.LoggedInEmployee.Id;

                _Context.Recruitment_Candidates.Add(_NewCareers);
                _Context.SaveChanges();

            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Recruitment_Candidates.Remove(_Context.Recruitment_Candidates.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.Recruitment_Candidate> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Recruitment_Candidates;
            }

            public static void Update(int Id, string Name, string Email, string Mobile, string Resume, int Careers_JobId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Recruitment_Candidate _NewCareers = _Context.Recruitment_Candidates.Where(a => a.Id == Id).FirstOrDefault();
                _NewCareers.Name = Name;
                _NewCareers.Email = Email;
                _NewCareers.Mobile = Mobile;
                _NewCareers.Resume = Resume;
                _NewCareers.Recruitment_JobsId = Careers_JobId;
                _Context.SaveChanges();
            }

            public static bool IsExist(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Recruitment_Candidates.Where(a => a.Name == Name).Count() > 0) ? true : false;
            }
            public static bool IsExist(int Id, string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Recruitment_Candidates.Where(a => a.Name == Name && a.Id != Id).Count() > 0) ? true : false;
            }
        }

        public class Jobs
        {
            public static IEnumerable<DAL.Recruitment_Job> Load()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Recruitment_Jobs;
            }

            public static void Insert(int StationsId, int DepartmentId, int JobTitleId, int NoOfPositions, decimal SalaryFrom, decimal SalaryTo, string Desc)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Recruitment_Job _NewCareers_Jobs = new DAL.Recruitment_Job();

                _NewCareers_Jobs.DepartmentId = DepartmentId;
                _NewCareers_Jobs.JobTitleId = JobTitleId;
                _NewCareers_Jobs.NoOfPositions = NoOfPositions;
                _NewCareers_Jobs.SalaryFrom = SalaryFrom;
                _NewCareers_Jobs.Describtion = Desc;
                _NewCareers_Jobs.SalaryTo = SalaryTo;
                _NewCareers_Jobs.StationsId = StationsId;
                _NewCareers_Jobs.CreationDate = DateTime.Now;
                _NewCareers_Jobs.AddedBy = Shared.LoggedInEmployee.Id;



                _NewCareers_Jobs.DepartmentId = DepartmentId;
                _Context.Recruitment_Jobs.Add(_NewCareers_Jobs);
                _Context.SaveChanges();
                DAL.JobTitle _JobTitle = BLL.JobTitle.GetAll().Where(a => a.Id == JobTitleId).FirstOrDefault();
                BLL.Notifications.InsertToAllEmployeeInSameStations(StationsId, "We recruiting now for this job " + _JobTitle.Name);

            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Recruitment_Jobs.Remove(_Context.Recruitment_Jobs.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static void Update(int Id, int StationsId, int DepartmentId, int JobTitleId, int NoOfPositions, decimal SalaryFrom, decimal SalaryTo, string Desc)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Recruitment_Job Careers_Jobs = _Context.Recruitment_Jobs.Where(a => a.Id == Id).FirstOrDefault();

                Careers_Jobs.DepartmentId = DepartmentId;
                Careers_Jobs.JobTitleId = JobTitleId;
                Careers_Jobs.NoOfPositions = NoOfPositions;
                Careers_Jobs.Describtion = Desc;
                Careers_Jobs.SalaryFrom = SalaryFrom;
                Careers_Jobs.SalaryTo = SalaryTo;
                Careers_Jobs.StationsId = StationsId;

                _Context.SaveChanges();
            }

            public static bool IsExist(int StationsId, int DepartmentId, int JobTitleId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Recruitment_Jobs.Where(a => a.StationsId == StationsId && a.DepartmentId == DepartmentId && a.JobTitleId == JobTitleId).Count() > 0) ? true : false;
            }
            public static bool IsExist(int Id, int StationsId, int DepartmentId, int JobTitleId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Recruitment_Jobs.Where(a => a.StationsId == StationsId && a.DepartmentId == DepartmentId && a.JobTitleId == JobTitleId && a.Id != Id).Count() > 0) ? true : false;
            }
        }

        public class Interviewers
        {
            public static IEnumerable<DAL.Recruitment_Interview> Load()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Recruitment_Interviews;
            }

            public static void Insert(string Name, string Mobile, DateTime Date, int Careers_JobsId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Recruitment_Interview _NewCareers_Interviews = new DAL.Recruitment_Interview();

                _NewCareers_Interviews.Recruitment_JobsId = Careers_JobsId;
                _NewCareers_Interviews.Name = Name;
                _NewCareers_Interviews.Mobile = Mobile;
                _NewCareers_Interviews.InterviewDate = Date;
                _NewCareers_Interviews.CreationDate = DateTime.Now;
                _NewCareers_Interviews.AddedBy = Shared.LoggedInEmployee.Id;

                _Context.Recruitment_Interviews.Add(_NewCareers_Interviews);
                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Recruitment_Interviews.Remove(_Context.Recruitment_Interviews.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static void Update(int Id, string Name, string Mobile, DateTime Date, int Careers_JobsId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Recruitment_Interview Careers_Interviews = _Context.Recruitment_Interviews.Where(a => a.Id == Id).FirstOrDefault();


                Careers_Interviews.Recruitment_JobsId = Careers_JobsId;
                Careers_Interviews.Name = Name;
                Careers_Interviews.Mobile = Mobile;
                Careers_Interviews.InterviewDate = Date;

                _Context.SaveChanges();
            }

            public static bool IsExist(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Recruitment_Interviews.Where(a => a.Name == Name).Count() > 0) ? true : false;
            }
            public static bool IsExist(int Id, string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Recruitment_Interviews.Where(a => a.Name == Name && a.Id != Id).Count() > 0) ? true : false;
            }

        }
    }
}