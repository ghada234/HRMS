using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Memo
    {
        public static void Insert(string Title, string Describtion, DateTime Date, int EmpId, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Memo _NewMemo = new DAL.Memo();

            _NewMemo.Date = Date;
            _NewMemo.Describtion = Describtion;
            _NewMemo.Title = Title;
            _NewMemo.FromEmployeeId = EmpId;
            _NewMemo.CreationDate = DateTime.Now;
            _NewMemo.AddedBy = Shared.LoggedInEmployee.Id;

            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)
                foreach (string item in _EmpList)
                    _NewMemo.Employee_Memos.Add(new DAL.Employee_Memo() { EmployeeId = int.Parse(item), MemoId = _NewMemo.Id });


            _Context.Memos.Add(_NewMemo);
            _Context.SaveChanges();

            BLL.Notifications.InsertToSpecifiedEmployees(EmpId,"You have a new Memmory",_EmpList);
        }

        public static void Update(int Id, string Title, string Describtion, int EmpId, DateTime Date, List<string> _EmpList)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Memo _NewMemo = _Context.Memos.Where(a => a.Id == Id).FirstOrDefault();

            _NewMemo.Date = Date;
            _NewMemo.Describtion = Describtion;
            _NewMemo.FromEmployeeId = EmpId;
            _NewMemo.Title = Title;

            foreach (var item in _Context.Employee_Memos.Where(a => a.MemoId == Id))
                _Context.Employee_Memos.Remove(item);
            if (_EmpList.Where(a => a.ToString() != "").Count() != 0)
                foreach (string item in _EmpList)
                    _NewMemo.Employee_Memos.Add(new DAL.Employee_Memo() { EmployeeId = int.Parse(item), MemoId = _NewMemo.Id });

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Memos.Remove(_Context.Memos.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Memo> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Memos;
        }

    }
}
