using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class News
    {
        public class News_Category
        {
            public static void Insert(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.News_Category _NewNews_Category = new DAL.News_Category();

                _NewNews_Category.Name = Name;
                _NewNews_Category.CreationDate = DateTime.Now;
                _NewNews_Category.AddedBy = Shared.LoggedInEmployee.Id;

                _Context.News_Categories.Add(_NewNews_Category);
                _Context.SaveChanges();

                // BLL.Notifications.InsertToAllEmployee("New News is live");

            }

            public static void Update(int Id, string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.News_Category _NewNews_Category = _Context.News_Categories.Where(a => a.Id == Id).FirstOrDefault();

                _NewNews_Category.Name = Name;
                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.News_Categories.Remove(_Context.News_Categories.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.News_Category> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.News_Categories;
            }

            public static bool IsExist(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.News_Categories.Where(a => a.Name == Name).Count() > 0) ? true : false;
            }
            public static bool IsExist(int Id, string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.News_Categories.Where(a => a.Name == Name && a.Id != Id).Count() > 0) ? true : false;
            }
        }

        public class News_Item
        {
            public static void Insert(int News_CategoryId, string Header, string Content, string Breif, DateTime _Date, string _Reference)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.News_Item _NewNews = new DAL.News_Item();

                _NewNews.Header = Header;
                _NewNews.Content = Content;
                _NewNews.Breif = Breif;

                _NewNews.Active = true;
                _NewNews.Reference = _Reference;


                _NewNews.News_CategoryId = News_CategoryId;
                _NewNews.Date = _Date;
                _NewNews.CreationDate = DateTime.Now;
                _NewNews.AddedBy = Shared.LoggedInEmployee.Id;

                _Context.News_Items.Add(_NewNews);
                _Context.SaveChanges();

                BLL.Notifications.InsertToAllEmployee("New News is live: " + Header);

            }

            public static void Update(string Header, string Content, string Breif, string _Reference, DateTime _Date, int News_CategoryId, int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.News_Item _NewNews = _Context.News_Items.Where(a => a.Id == Id).FirstOrDefault();

                _NewNews.Header = Header;
                _NewNews.Content = Content;
                _NewNews.Breif = Breif;
                _NewNews.Reference = _Reference;
                _NewNews.News_CategoryId = News_CategoryId;
                _NewNews.Date = _Date;

                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.News_Items.Remove(_Context.News_Items.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.News_Item> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.News_Items;
            }

            public static bool IsExist(string Breif, DateTime Date)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.News_Items.Where(a => a.Breif == Breif && a.Date.Year == Date.Year && a.Date.Month == Date.Month && a.Date.Day == Date.Day).Count() == 0) ? false : true;
            }
        }
    }
}