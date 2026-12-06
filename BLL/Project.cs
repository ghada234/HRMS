using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Project
    {
        public static void Insert(string Name, string ContactPerson, string ContactTele, string ProjectDescription, DateTime StartDate, DateTime EndDate, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Project _NewProject = new DAL.Project();

            _NewProject.Name = Name;
            _NewProject.ContactPerson = ContactPerson;
            _NewProject.ContactTele = ContactTele;
            _NewProject.EndDate = EndDate;
            _NewProject.ProjectDescription = ProjectDescription;
            _NewProject.StartDate = StartDate;
            _NewProject.CreationDate = DateTime.Now;
            _NewProject.AddedBy = Shared.LoggedInEmployee.Id;

            foreach (string item in _EmpList)
                _NewProject.Employee_Projects.Add(new DAL.Employee_Project() { EmployeeId = int.Parse(item), ProjectsId = _NewProject.Id });


            _Context.Projects.Add(_NewProject);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "New Project has been added to you ", _EmpList);

        }

        public static void Update(int Id, string Name, string ContactPerson, string ContactTele, string ProjectDescription, DateTime StartDate, DateTime EndDate, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Project _NewProject = _Context.Projects.Where(a => a.Id == Id).FirstOrDefault();


            _NewProject.Name = Name;
            _NewProject.ContactPerson = ContactPerson;
            _NewProject.ContactTele = ContactTele;
            _NewProject.EndDate = EndDate;
            _NewProject.ProjectDescription = ProjectDescription;
            _NewProject.StartDate = StartDate;

            foreach (DAL.Employee_Project item in _Context.Employee_Projects.Where(a => a.ProjectsId == Id))
                _Context.Employee_Projects.Remove(item);
            foreach (string item in _EmpList)
                _NewProject.Employee_Projects.Add(new DAL.Employee_Project() { EmployeeId = int.Parse(item), ProjectsId = _NewProject.Id });

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Projects.Remove(_Context.Projects.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Project> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Projects;
        }

        public static bool IsExist(string Name)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Projects.Where(a => a.Name == Name).Count() == 0) ? false : true;
        }
        public static bool IsExist(int Id, string Name)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Projects.Where(a => a.Name == Name && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
