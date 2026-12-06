using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Resignation
    {
        public static void Insert(int EmployeeId, DateTime NoticeDate, DateTime ResignationDate, string Reason)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Resignation _NewResignation = new DAL.Resignation();

            _NewResignation.EmployeeId = EmployeeId;
            _NewResignation.NoticeDate = NoticeDate;
            _NewResignation.Reason = Reason;
            _NewResignation.ResignationsDate = ResignationDate;
            _NewResignation.CreationDate = DateTime.Now;
            _NewResignation.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Resignations.Add(_NewResignation);


            // Insert IN Employee Exit
            DAL.EmployeeExit _NewEmployeeExit = new DAL.EmployeeExit();
            _NewEmployeeExit.Date = ResignationDate;
            _NewEmployeeExit.CreationDate = DateTime.Now;
            _NewEmployeeExit.AddedBy = BLL.Shared.LoggedInEmployee.Id;
            _NewEmployeeExit.Describtion = Reason;
            _NewEmployeeExit.EmployeeId = EmployeeId;
            _NewEmployeeExit.IsConductedInterview = true;
            _NewEmployeeExit.Type = (int)BLL.Shared.Enums.ExitType.Resignation;
            _Context.EmployeeExits.Add(_NewEmployeeExit);


            _Context.SaveChanges();

        }

        public static void Update(int Id, int EmployeeId, DateTime NoticeDate, DateTime ResignationDate, string Reason)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Resignation _NewResignation = _Context.Resignations.Where(a => a.Id == Id).FirstOrDefault();
            
            // Delete Old First
            int oldEMp = _NewResignation.EmployeeId;
            DAL.EmployeeExit _oldEmpExitRecord = _Context.EmployeeExits.Where(a => a.EmployeeId == oldEMp).FirstOrDefault();
            if (_oldEmpExitRecord != null)
                _Context.EmployeeExits.Remove(_oldEmpExitRecord);


            //====================================
            _NewResignation.EmployeeId = EmployeeId;
            _NewResignation.NoticeDate = NoticeDate;
            _NewResignation.Reason = Reason;
            _NewResignation.ResignationsDate = ResignationDate;
            //====================================


            // Add New
            DAL.EmployeeExit _NewEmployeeExit = new DAL.EmployeeExit();
            _NewEmployeeExit.Date = ResignationDate;
            _NewEmployeeExit.CreationDate = DateTime.Now;
            _NewEmployeeExit.AddedBy = BLL.Shared.LoggedInEmployee.Id;
            _NewEmployeeExit.Describtion = Reason;
            _NewEmployeeExit.EmployeeId = EmployeeId;
            _NewEmployeeExit.IsConductedInterview = true;
            _NewEmployeeExit.Type = (int)BLL.Shared.Enums.ExitType.Resignation;
            _Context.EmployeeExits.Add(_NewEmployeeExit);


            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();

            // Delete From Resignation
            DAL.Resignation _Resignation = _Context.Resignations.Where(a => a.Id == Id).FirstOrDefault();
            _Context.Resignations.Remove(_Resignation);
            // Delete From Employee Exit
            int Type = (int)BLL.Shared.Enums.ExitType.Resignation;
            _Context.EmployeeExits.Remove(_Context.EmployeeExits.Where(a => a.EmployeeId == _Resignation.EmployeeId && a.Type == Type).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Resignation> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Resignations;
        }

        public static bool IsExist(int EmployeeId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Resignations.Where(a => a.EmployeeId == EmployeeId).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, int EmployeeId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Resignations.Where(a => a.EmployeeId == EmployeeId && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
