using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Blog
    {
        public class Photos
        {
            public static void Insert(string FileName, string Title, string Description, DateTime Date)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Photo _NewPhotos = new DAL.Blogs_Photo();

                _NewPhotos.Title = Title;
                _NewPhotos.Date = Date;
                _NewPhotos.Description = Description;
                _NewPhotos.FileName = FileName;
                _NewPhotos.CreationDate = DateTime.Now;
                _NewPhotos.AddedBy = Shared.LoggedInEmployee.Id;


                _Context.Blogs_Photos.Add(_NewPhotos);
                _Context.SaveChanges();

                DAL.Employee _Emp = BLL.Employee.LoadAllNotIncludingInEmployeeExit().Where(a => a.Id == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();
                BLL.Notifications.InsertToAllEmployeeInSameDepartment(BLL.Shared.LoggedInEmployee.Id, _Emp.FirstName + " " + _Emp.MiddleName + " " + _Emp.LastName + " added new blog with title " + Title);

            }

            public static void Update(string FileName, string Title, string Description, DateTime Date, int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Photo _Photos = _Context.Blogs_Photos.Where(a => a.Id == Id).FirstOrDefault();
                _Photos.Date = Date;
                _Photos.Description = Description;
                _Photos.FileName = FileName;

                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Blogs_Photos.Remove(_Context.Blogs_Photos.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.Blogs_Photo> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Blogs_Photos;
            }

        }

        public class Videos
        {
            public static void Insert(string FileName, string Title, string Description, DateTime Date)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Video _NewVideos = new DAL.Blogs_Video();

                _NewVideos.Title = Title;
                _NewVideos.Date = Date;
                _NewVideos.Description = Description;
                _NewVideos.FileName = FileName;
                _NewVideos.CreationDate = DateTime.Now;
                _NewVideos.AddedBy = Shared.LoggedInEmployee.Id;


                _Context.Blogs_Videos.Add(_NewVideos);
                _Context.SaveChanges();
            }

            public static void Update(string FileName, string Title, string Description, DateTime Date, int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Video _Videos = _Context.Blogs_Videos.Where(a => a.Id == Id).FirstOrDefault();
                _Videos.Title = Title;
                _Videos.Date = Date;
                _Videos.Description = Description;
                _Videos.FileName = FileName;
                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Blogs_Videos.Remove(_Context.Blogs_Videos.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.Blogs_Video> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Blogs_Videos;
            }
        }

        public class Category
        {
            public static void Insert(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Category _NewBlogs_Category = new DAL.Blogs_Category();
                _NewBlogs_Category.Name = Name;
                _NewBlogs_Category.CreationDate = DateTime.Now;
                _NewBlogs_Category.AddedBy = Shared.LoggedInEmployee.Id;

                _Context.Blogs_Categories.Add(_NewBlogs_Category);
                _Context.SaveChanges();
            }

            public static void Update(string Name, int Blogs_CategoryId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Category _Blogs_Category = _Context.Blogs_Categories.Where(a => a.Id == Blogs_CategoryId).FirstOrDefault();
                _Blogs_Category.Name = Name;
                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Blogs_Categories.Remove(_Context.Blogs_Categories.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.Blogs_Category> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Blogs_Categories;
            }

            public static bool IsExist(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Blogs_Categories.Where(a => a.Name.Trim().ToLower() == Name.Trim().ToLower()).Count() > 0) ? true : false;
            }
            public static bool IsExist(int Id, string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.Blogs_Categories.Where(a => a.Name.Trim().ToLower() == Name.Trim().ToLower() && a.Id != Id).Count() > 0) ? true : false;
            }
        }

        public static void Insert(DateTime Date, string Title, string Description, int Blogs_CategoryId, List<DAL.Blogs_Photo> _Photos, List<DAL.Blogs_Video> _Videos)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Blog _NewBlogs = new DAL.Blog();

            _NewBlogs.Blogs_CategoryId = Blogs_CategoryId;
            _NewBlogs.Date = Date;
            _NewBlogs.Title = Title;
            _NewBlogs.LikeCount = 0;
            _NewBlogs.DisLikeCount = 0;

            _NewBlogs.Description = Description;
            _NewBlogs.CreationDate = DateTime.Now;
            _NewBlogs.AddedBy = Shared.LoggedInEmployee.Id;


            foreach (DAL.Blogs_Video item in _Videos)
            {
                _NewBlogs.Blogs_Videos.Add(item);
            }
            foreach (DAL.Blogs_Photo item in _Photos)
            {
                _NewBlogs.Blogs_Photos.Add(item);
            }


            _Context.Blogs.Add(_NewBlogs);
            _Context.SaveChanges();
        }

        public static void Update(string Title, string Description, int Blogs_CategoryId, DateTime Date, int BlogsId, List<DAL.Blogs_Photo> _Photos, List<DAL.Blogs_Video> _Videos)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Blog  _Blogs = _Context.Blogs .Where(a => a.Id == BlogsId).FirstOrDefault();

            _Blogs.Date = Date;
            _Blogs.Title = Title;
            _Blogs.Description = Description;
            List<DAL.Blogs_Photo> _NewList = _Blogs.Blogs_Photos.ToList();
            foreach (DAL.Blogs_Photo item in _NewList)// Remove Old
            {
                _Context.Blogs_Photos.Remove(item);
            }
            _Context.SaveChanges();

            foreach (DAL.Blogs_Photo item in _Photos)// Add New
            {
                _Blogs.Blogs_Photos.Add(item);
            }

            List<DAL.Blogs_Video> _NewList2 = _Blogs.Blogs_Videos.ToList();
            foreach (DAL.Blogs_Video item in _NewList2)// Remove Old
            {
                _Context.Blogs_Videos.Remove(item);
            }
            _Context.SaveChanges();

            foreach (DAL.Blogs_Video item in _Videos)// Add New
            {
                _Blogs.Blogs_Videos.Add(item);
            }

            _Context.SaveChanges();
        }

        public static void Delete(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            _Context.Blogs.Remove(_Context.Blogs.Where(a => a.Id == Id).FirstOrDefault());
            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Blog> GetAll()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Blogs;
        }
        public static void IncreaseLikeCount(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Blog _Comment = _Context.Blogs.Where(a => a.Id == Id).FirstOrDefault();
            _Comment.LikeCount += 1;
            _Context.SaveChanges();
        }
        public static void DecreaseLikeCount(int Id)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Blog _Comment = _Context.Blogs.Where(a => a.Id == Id).FirstOrDefault();
            _Comment.DisLikeCount += 1;
            _Context.SaveChanges();
        }


        public class Comments
        {
            public static void Insert(int BlogsId, string Comment, DateTime Date)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Comment _NewBlogs_Comments = new DAL.Blogs_Comment();


                _NewBlogs_Comments.BlogsId = BlogsId;
                _NewBlogs_Comments.Comment = Comment;
                _NewBlogs_Comments.CreationDate = DateTime.Now;
                _NewBlogs_Comments.Date = Date;
                _NewBlogs_Comments.EmployeeId = Shared.LoggedInEmployee.Id;
                _NewBlogs_Comments.LikeCount = 0;
                _NewBlogs_Comments.DisLikeCount = 0;
                _NewBlogs_Comments.CreationDate = DateTime.Now;


                _NewBlogs_Comments.CreationDate = DateTime.Now;

                _Context.Blogs_Comments.Add(_NewBlogs_Comments);
                _Context.SaveChanges();
            }

            public static void Update(int BlogsId, string Title, string Comment, DateTime Date, int Blogs_CommentsId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Comment _Blogs_Comments = _Context.Blogs_Comments.Where(a => a.Id == Blogs_CommentsId).FirstOrDefault();


                _Blogs_Comments.BlogsId = BlogsId;
                _Blogs_Comments.Comment = Comment;
                _Blogs_Comments.Date = Date;
                _Blogs_Comments.EmployeeId = Shared.LoggedInEmployee.Id;

                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.Blogs_Comments.Remove(_Context.Blogs_Comments.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.Blogs_Comment> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Blogs_Comments;
            }

            public static void IncreaseLikeCount(int CommentId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Comment _Comment = _Context.Blogs_Comments.Where(a => a.Id == CommentId).FirstOrDefault();
                _Comment.LikeCount += 1;
                _Context.SaveChanges();
            }
            public static void DecreaseLikeCount(int CommentId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Blogs_Comment _Comment = _Context.Blogs_Comments.Where(a => a.Id == CommentId).FirstOrDefault();
                _Comment.DisLikeCount += 1;
                _Context.SaveChanges();
            }
        }
    }

}
