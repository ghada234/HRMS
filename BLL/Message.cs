using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Messages
    {
        public static void Insert(string Message, int To, int ParentId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Message _NewMessages = new DAL.Message();
            _NewMessages.FromEMployeeId = Shared.LoggedInEmployee.Id;
            _NewMessages.ToEmployeeId = To;
            _NewMessages.CreationDate = DateTime.Now;
            _NewMessages.IsRead = false;
            _NewMessages.Message1 = Message;
            _NewMessages.ParentId = ParentId;
            _Context.Messages.Add(_NewMessages);
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Message> Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Messages;
        }

        public static void Read(int From, int To)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            foreach (var item in _Context.Messages.Where(a => a.FromEMployeeId == From && a.ToEmployeeId == To).ToList())
                item.IsRead = true;
            _Context.SaveChanges();
        }
    }
}
