using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Termination
    {
        public static void Insert(string Title, string Describtion, DateTime Date, List<int> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Termination _NewTermination = new DAL.Termination();

            _NewTermination.Date = Date;
            _NewTermination.Describtion = Describtion;
            _NewTermination.Title = Title;
            _NewTermination.CreationDate = DateTime.Now;
            _NewTermination.AddedBy = Shared.LoggedInEmployee.Id;

            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)
                foreach (int item in _EmpList)
                    _NewTermination.Employee_Terminations.Add(new DAL.Employee_Termination() { EmployeeId = item, TerminationId = _NewTermination.Id });
            _Context.Terminations.Add(_NewTermination);

            // Insert IN Employee Exit
            foreach (int item in _EmpList)
            {
                DAL.EmployeeExit _NewEmployeeExit = new DAL.EmployeeExit();
                _NewEmployeeExit.Date = Date;
                _NewEmployeeExit.CreationDate = DateTime.Now;
                _NewEmployeeExit.AddedBy = BLL.Shared.LoggedInEmployee.Id;
                _NewEmployeeExit.Describtion = Describtion;
                _NewEmployeeExit.EmployeeId = item;
                _NewEmployeeExit.IsConductedInterview = true;
                _NewEmployeeExit.Type = (int)BLL.Shared.Enums.ExitType.Termination_by_Mutual_Agreement;
                _Context.EmployeeExits.Add(_NewEmployeeExit);
            }
            _Context.SaveChanges();

        }

        public static void Update(int Id, string Title, string Describtion, DateTime Date, List<int> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Termination _NewTermination = _Context.Terminations.Where(a => a.Id == Id).FirstOrDefault();



            _NewTermination.Date = Date;
            _NewTermination.Describtion = Describtion;
            _NewTermination.Title = Title;

            // Delete From Employee Exit
            List<int> _oldempList = _NewTermination.Employee_Terminations.Where(a => a.TerminationId == Id).Select(a => a.EmployeeId).ToList();
            foreach (int item in _oldempList)
            {
                _Context.EmployeeExits.Remove(_Context.EmployeeExits.Where(a => a.EmployeeId == item).FirstOrDefault());
            }


            // Delete From Terminiations
            foreach (var item in _Context.Employee_Terminations.Where(a => a.TerminationId == Id))
                _Context.Employee_Terminations.Remove(item);

            //Add New in termination and employee exit
            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)
                foreach (int item in _EmpList)
                {
                    // 
                    _NewTermination.Employee_Terminations.Add(new DAL.Employee_Termination() { EmployeeId = item, TerminationId = _NewTermination.Id });

                    DAL.EmployeeExit _NewEmployeeExit = new DAL.EmployeeExit();
                    _NewEmployeeExit.Date = Date;
                    _NewEmployeeExit.CreationDate = DateTime.Now;
                    _NewEmployeeExit.AddedBy = BLL.Shared.LoggedInEmployee.Id;
                    _NewEmployeeExit.Describtion = Describtion;
                    _NewEmployeeExit.EmployeeId = item;
                    _NewEmployeeExit.IsConductedInterview = true;
                    _NewEmployeeExit.Type = (int)BLL.Shared.Enums.ExitType.Termination_by_Mutual_Agreement;
                    _Context.EmployeeExits.Add(_NewEmployeeExit);
                }
            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Terminations.Remove(_Context.Terminations.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Termination> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Terminations;
        }

    }
}
