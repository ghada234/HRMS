using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class JobTitle
    {
        public static void Insert(string Name, string Describtion, int ParentId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.JobTitle _NewJobTitle = new DAL.JobTitle();

            _NewJobTitle.Describtion = Describtion;
            _NewJobTitle.Name = Name;
            _NewJobTitle.ParentId = ParentId;
            _NewJobTitle.CreationDate = DateTime.Now;
            _NewJobTitle.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.JobTitles.Add(_NewJobTitle);
            _Context.SaveChanges();


        }

        public static void Update(int Id, string Name, string Describtion, int ParentId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.JobTitle _NewJobTitle = _Context.JobTitles.Where(a => a.Id == Id).FirstOrDefault();

            _NewJobTitle.Describtion = Describtion;
            _NewJobTitle.Name = Name;
            _NewJobTitle.ParentId = ParentId;
            _NewJobTitle.CreationDate = DateTime.Now;
            _NewJobTitle.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.JobTitles.Remove(_Context.JobTitles.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.JobTitle> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.JobTitles;
        }
        public static bool IsExist(string Name)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.JobTitles.Where(a => a.Name == Name).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, string Name)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.JobTitles.Where(a => a.Name == Name && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
