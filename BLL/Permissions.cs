using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{

    public class Permission
    {
        public static void Insert(int EmployeeId, int MenuItemsId, bool CanInsert, bool CanView, bool CanDelete, bool CanEdit)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Permission _Permission = new DAL.Permission();

            _Permission.ToEmployeeId = EmployeeId;
            _Permission.MenuItemsId = MenuItemsId;
            _Permission.CanView = CanView;
            _Permission.CanEdit = CanEdit;
            _Permission.CanInsert = CanInsert;
            _Permission.CanDelete = CanDelete;
            _Permission.CreationDate = DateTime.Now;
            _Permission.AddedBy = BLL.Shared.LoggedInEmployee.Id;

            _Context.Permissions.Add(_Permission);
            _Context.SaveChanges();
        }

        public static void Update(int EmployeeId, int MenuItemsId, bool CanInsert, bool CanView, bool CanDelete, bool CanEdit)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Permission _Permission = _Context.Permissions.Where(a => a.ToEmployeeId == EmployeeId && a.MenuItemsId == MenuItemsId).FirstOrDefault();
            _Permission.ToEmployeeId = EmployeeId;
            _Permission.MenuItemsId = MenuItemsId;
            _Permission.CanView = CanView;
            _Permission.CanEdit = CanEdit;
            _Permission.CanInsert = CanInsert;
            _Permission.CanDelete = CanDelete;
            _Context.SaveChanges();

            Notifications.InsertToSpecifiedEmployees(BLL.Shared.LoggedInEmployee.Id, "Permission Changed.", new List<string>() { EmployeeId.ToString() });
        }

        public static IEnumerable<DAL.Permission> Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Permissions;
        }

        public static void Delete(int _PermissionId)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Permission _Permission = _Context.Permissions.Where(a => a.Id == _PermissionId).FirstOrDefault();
            _Context.Permissions.Remove(_Permission);
            _Context.SaveChanges();
        }

        public static List<DAL.Permission> MyPermissions()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Permissions.Where(a => a.ToEmployeeId == BLL.Shared.LoggedInEmployee.Id).ToList();
        }

        public static bool CanView(string PageName)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Permissions.Where(a => a.ToEmployeeId == BLL.Shared.LoggedInEmployee.Id && a.MenuItems.NavigateURL == PageName).FirstOrDefault().CanView;
        }

        public static bool CanInsert(string PageName)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Permissions.Where(a => a.ToEmployeeId == BLL.Shared.LoggedInEmployee.Id && a.MenuItems.NavigateURL == PageName).FirstOrDefault().CanInsert;
        }

        public static bool CanEdit(string PageName)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Permissions.Where(a => a.ToEmployeeId == BLL.Shared.LoggedInEmployee.Id && a.MenuItems.NavigateURL == PageName).FirstOrDefault().CanEdit;
        }
    }

    public class MenuItems
    {
        public static IEnumerable<DAL.MenuItem > Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.MenuItems;
        }
    }
}

