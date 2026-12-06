using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class TimeSheet
    {
        public class Phase
        {
            public static void Insert(string Name)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.TimeSheet_Phase _NewTimeSheet_Phase = new DAL.TimeSheet_Phase();
                _NewTimeSheet_Phase.Name = Name;
                _NewTimeSheet_Phase.CreationDate = DateTime.Now;
                _NewTimeSheet_Phase.AddedBy = Shared.LoggedInEmployee.Id;

                _Context.TimeSheet_Phases.Add(_NewTimeSheet_Phase);
                _Context.SaveChanges();
            }

            public static void Update(string Name, int TimeSheet_PhaseId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.TimeSheet_Phase _TimeSheet_Phase = _Context.TimeSheet_Phases.Where(a => a.Id == TimeSheet_PhaseId).FirstOrDefault();
                _TimeSheet_Phase.Name = Name;
                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.TimeSheet_Phases.Remove(_Context.TimeSheet_Phases.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }

            public static IEnumerable<DAL.TimeSheet_Phase> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.TimeSheet_Phases;
            }

            public static bool IsExist(string _Phase)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.TimeSheet_Phases.Where(a => a.Name.Trim().ToLower() == _Phase.Trim().ToLower()).Count() > 0) ? true : false;
            }
            public static bool IsExist(int Id, string _Phase)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.TimeSheet_Phases.Where(a => a.Name.Trim().ToLower() == _Phase.Trim().ToLower() && a.Id != Id).Count() > 0) ? true : false;
            }
        }

        public class Record
        {
            public static void Insert(DateTime Date, string Note, int RequiredTimeInMinuts, int TimeSheet_PhaseId, int TimeSheet_ProjectId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.TimeSheet_Record _NewTimeSheet_Record = new DAL.TimeSheet_Record();

                _NewTimeSheet_Record.EmployeeId = Shared.LoggedInEmployee.Id;
                _NewTimeSheet_Record.CreationDate = DateTime.Now;
                _NewTimeSheet_Record.Date = Date;
                _NewTimeSheet_Record.Note = Note;
                _NewTimeSheet_Record.RequiredTimeInMinuts = RequiredTimeInMinuts;
                _NewTimeSheet_Record.TimeSheet_PhaseId = TimeSheet_PhaseId;
                _NewTimeSheet_Record.ProjectsId = TimeSheet_ProjectId;

                _Context.TimeSheet_Records.Add(_NewTimeSheet_Record);
                _Context.SaveChanges();
            }

            public static void Update(DateTime Date, string Note, int RequiredTimeInMinuts, int TimeSheet_PhaseId, int TimeSheet_ProjectId, int TimeSheet_RecordId)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.TimeSheet_Record _TimeSheet_Record = _Context.TimeSheet_Records.Where(a => a.Id == TimeSheet_RecordId).FirstOrDefault();

                _TimeSheet_Record.Date = Date;
                _TimeSheet_Record.Note = Note;
                _TimeSheet_Record.RequiredTimeInMinuts = RequiredTimeInMinuts;
                _TimeSheet_Record.TimeSheet_PhaseId = TimeSheet_PhaseId;
                _TimeSheet_Record.ProjectsId = TimeSheet_ProjectId;

                _Context.SaveChanges();
            }

            public static void Delete(int Id)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                _Context.TimeSheet_Records.Remove(_Context.TimeSheet_Records.Where(a => a.Id == Id).FirstOrDefault());
                _Context.SaveChanges();
            }
            public static bool IsExist(int PhaseId, int ProjectId, DateTime Date)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.TimeSheet_Records.Where(a => a.TimeSheet_PhaseId == PhaseId && a.ProjectsId == ProjectId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day).Count() > 0) ? true : false;

            }
            public static bool IsExist(int Id, int PhaseId, int ProjectId, DateTime Date)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return (_Context.TimeSheet_Records.Where(a => a.TimeSheet_PhaseId == PhaseId && a.ProjectsId == ProjectId && a.CreationDate.Year == Date.Year && a.CreationDate.Month == Date.Month && a.CreationDate.Day == Date.Day && a.Id != Id).Count() > 0) ? true : false;


            }
            public static IEnumerable<DAL.TimeSheet_Record> GetAll()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.TimeSheet_Records;
            }
        }

        public class Attendance
        {
            public static TimeSpan TotalHoursAttended(int EmployeeId, DateTime StartDate, DateTime EndDate)
            {
                List<DAL.Attendance> _AttendedDayes = BLL.TimeSheet.Attendance.Load().Where
                    (a => a.Calender.Date >= StartDate && a.Calender.Date <= EndDate && a.EmployeeId == EmployeeId).ToList();
                TimeSpan _Span = new TimeSpan();
                List<TimeSpan> _list = new List<TimeSpan>();
                foreach (DAL.Attendance item in _AttendedDayes)
                    _list.Add(new TimeSpan(item.SignOut.Value.Hour, item.SignOut.Value.Minute, item.SignOut.Value.Second) -
                        new TimeSpan(item.SignIn.Value.Hour, item.SignIn.Value.Minute, item.SignIn.Value.Second));
                foreach (TimeSpan item in _list)
                    _Span += item;
                return _Span;
            }

            public static bool HasCalenderRecord(int EmployeeId)
            {
                if (BLL.TimeSheet.Attendance.Load().Where(a => a.EmployeeId == EmployeeId &&
                      a.Calender.Date.Year == DateTime.Now.Year &&
                      a.Calender.Date.Month == DateTime.Now.Month &&
                      a.Calender.Date.Day == DateTime.Now.Day).FirstOrDefault() == null)
                    return false;
                return true;
            }

            public static bool IsAttendToday(int EmployeeId)
            {
                if (BLL.TimeSheet.Attendance.Load().Where(a => a.EmployeeId == EmployeeId &&
                      a.Calender.Date.Year == DateTime.Now.Year &&
                      a.Calender.Date.Month == DateTime.Now.Month &&
                      a.Calender.Date.Day == DateTime.Now.Day).FirstOrDefault().SignIn == null)
                    return false;
                return true;
            }

            public static bool IsLeavedToday(int EmployeeId)
            {
                if (BLL.TimeSheet.Attendance.Load().Where(a => a.EmployeeId == EmployeeId &&
                      a.Calender.Date.Year == DateTime.Now.Year &&
                      a.Calender.Date.Month == DateTime.Now.Month &&
                      a.Calender.Date.Day == DateTime.Now.Day).FirstOrDefault().SignOut == null)
                    return false;
                return true;
            }

            public static DateTime AttendedDate(int EmployeeId)
            {
                return BLL.TimeSheet.Attendance.Load().Where(a =>
                      a.EmployeeId == EmployeeId &&
                      a.Calender.Date.Year == DateTime.Now.Year &&
                      a.Calender.Date.Month == DateTime.Now.Month &&
                      a.Calender.Date.Day == DateTime.Now.Day).FirstOrDefault().SignIn.Value;
            }

            public static DateTime LeavedDate(int EmployeeId)
            {
                return BLL.TimeSheet.Attendance.Load().Where(a =>
                      a.EmployeeId == EmployeeId &&
                      a.Calender.Date.Year == DateTime.Now.Year &&
                      a.Calender.Date.Month == DateTime.Now.Month &&
                      a.Calender.Date.Day == DateTime.Now.Day).FirstOrDefault().SignOut.Value;
            }

            public class SignIn
            {
                public static void Casual(DateTime SignIn, string SignInDescribtion)
                {
                    DAL.HRMSContext _Context = new DAL.HRMSContext();
                    DAL.Attendance _Attendance = _Context.Attendances.Where(t => t.Calender.Date.Day == SignIn.Day && t.Calender.Date.Month == SignIn.Month && t.Calender.Date.Year == SignIn.Year && t.EmployeeId == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();

                    if (_Attendance == null)
                    {
                        DAL.Attendance _NewAttendance = new DAL.Attendance();
                        _NewAttendance.EmployeeId = Shared.LoggedInEmployee.Id;
                        _NewAttendance.CalenderId = _Context.Calenders.Where(t => t.Date.Day == DateTime.Now.Day && t.Date.Month == DateTime.Now.Month && t.Date.Year == DateTime.Now.Year).FirstOrDefault().Id;
                        _NewAttendance.CreationDate = DateTime.Now;
                        _NewAttendance.SignIn = SignIn;
                        _NewAttendance.SignInDescribtion = SignInDescribtion;
                        _NewAttendance.SignInStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Casual;
                        _Context.Attendances.Add(_NewAttendance);
                    }
                    else
                    {
                        _Attendance.SignIn = SignIn;
                        _Attendance.SignInDescribtion = SignInDescribtion;
                        _Attendance.SignInStatus = (int)BLL.Shared.Enums.AttendanceSignInStatus.Casual;
                    }

                    _Context.SaveChanges();
                }

                public static void Meeting(DateTime SignIn, string SignInDescribtion)
                {
                    DAL.HRMSContext _Context = new DAL.HRMSContext();
                    DAL.Attendance _Attendance = _Context.Attendances.Where(t => t.Calender.Date.Day == SignIn.Day && t.Calender.Date.Month == SignIn.Month && t.Calender.Date.Year == SignIn.Year && t.EmployeeId == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();

                    if (_Attendance == null)
                    {
                        DAL.Attendance _NewAttendance = new DAL.Attendance();
                        _NewAttendance.EmployeeId = Shared.LoggedInEmployee.Id;
                        _NewAttendance.CalenderId = _Context.Calenders.Where(t => t.Date.Day == DateTime.Now.Day && t.Date.Month == DateTime.Now.Month && t.Date.Year == DateTime.Now.Year).FirstOrDefault().Id;
                        _NewAttendance.CreationDate = DateTime.Now;
                        _NewAttendance.SignIn = SignIn;
                        _NewAttendance.SignInDescribtion = SignInDescribtion;
                        _NewAttendance.SignInStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Meeting;
                        _Context.Attendances.Add(_NewAttendance);
                    }
                    else
                    {
                        _Attendance.SignIn = SignIn;
                        _Attendance.SignInDescribtion = SignInDescribtion;
                        _Attendance.SignInStatus = (int)BLL.Shared.Enums.AttendanceSignInStatus.Meeting;
                    }
                    _Context.SaveChanges();
                }

                public static void Regular(DateTime SignIn)
                {
                    DAL.HRMSContext _Context = new DAL.HRMSContext();
                    DAL.Attendance _Attendance = _Context.Attendances.Where(t => t.Calender.Date.Day == SignIn.Day && t.Calender.Date.Month == SignIn.Month && t.Calender.Date.Year == SignIn.Year && t.EmployeeId == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();

                    if (_Attendance == null)
                    {
                        DAL.Attendance _NewAttendance = new DAL.Attendance();
                        _NewAttendance.EmployeeId = Shared.LoggedInEmployee.Id;
                        _NewAttendance.CalenderId = _Context.Calenders.Where(t => t.Date.Day == DateTime.Now.Day && t.Date.Month == DateTime.Now.Month && t.Date.Year == DateTime.Now.Year).FirstOrDefault().Id;
                        _NewAttendance.CreationDate = DateTime.Now;
                        _NewAttendance.SignIn = SignIn;
                        _NewAttendance.SignInStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Regular;
                        _Context.Attendances.Add(_NewAttendance);
                    }
                    else
                    {
                        _Attendance.SignIn = SignIn;
                        _Attendance.SignInStatus = (int)BLL.Shared.Enums.AttendanceSignInStatus.Regular;
                    }
                    _Context.SaveChanges();
                }
            }
            public class SignOut
            {
                public static void Casual(DateTime SignOut, string SignOutDescribtion)
                {
                    DAL.HRMSContext _Context = new DAL.HRMSContext();
                    DAL.Attendance _Attendance = _Context.Attendances.Where(t => t.Calender.Date.Day == SignOut.Day && t.Calender.Date.Month == SignOut.Month && t.Calender.Date.Year == SignOut.Year && t.EmployeeId == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();

                    if (_Attendance == null)// sign out without sign in Case: Forget sign in
                    {
                        DAL.Attendance _NewAttendance = new DAL.Attendance();
                        _NewAttendance.EmployeeId = Shared.LoggedInEmployee.Id;
                        _NewAttendance.CalenderId = _Context.Calenders.Where(t => t.Date.Day == DateTime.Now.Day && t.Date.Month == DateTime.Now.Month && t.Date.Year == DateTime.Now.Year).FirstOrDefault().Id;
                        _NewAttendance.CreationDate = DateTime.Now;
                        _NewAttendance.SignOut = SignOut;
                        _NewAttendance.SignOutDescribtion = SignOutDescribtion;
                        _NewAttendance.SignOutStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Casual;
                        _Context.Attendances.Add(_NewAttendance);
                    }
                    else
                    {
                        _Attendance.SignOut = SignOut;
                        _Attendance.SignOutDescribtion = SignOutDescribtion;
                        _Attendance.SignOutStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Casual;
                    }
                    _Context.SaveChanges();
                }

                public static void Meeting(DateTime SignOut, string SignOutDescribtion)
                {
                    DAL.HRMSContext _Context = new DAL.HRMSContext();
                    DAL.Attendance _Attendance = _Context.Attendances.Where(t => t.Calender.Date.Day == SignOut.Day && t.Calender.Date.Month == SignOut.Month && t.Calender.Date.Year == SignOut.Year && t.EmployeeId == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();

                    if (_Attendance == null)// sign out without sign in Case: Forget sign in
                    {
                        DAL.Attendance _NewAttendance = new DAL.Attendance();
                        _NewAttendance.EmployeeId = Shared.LoggedInEmployee.Id;
                        _NewAttendance.CalenderId = _Context.Calenders.Where(t => t.Date.Day == DateTime.Now.Day && t.Date.Month == DateTime.Now.Month && t.Date.Year == DateTime.Now.Year).FirstOrDefault().Id;
                        _NewAttendance.CreationDate = DateTime.Now;
                        _NewAttendance.SignOut = SignOut;
                        _NewAttendance.SignOutDescribtion = SignOutDescribtion;
                        _NewAttendance.SignOutStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Meeting;

                        _Context.Attendances.Add(_NewAttendance);
                    }
                    else
                    {
                        _Attendance.SignOut = SignOut;
                        _Attendance.SignOutDescribtion = SignOutDescribtion;
                        _Attendance.SignOutStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Meeting;
                    }

                    _Context.SaveChanges();
                }

                public static void Regular(DateTime SignOut)
                {
                    DAL.HRMSContext _Context = new DAL.HRMSContext();
                    DAL.Attendance _Attendance = _Context.Attendances.Where(t => t.Calender.Date.Day == SignOut.Day && t.Calender.Date.Month == SignOut.Month && t.Calender.Date.Year == SignOut.Year && t.EmployeeId == BLL.Shared.LoggedInEmployee.Id).FirstOrDefault();

                    if (_Attendance == null)// sign out without sign in Case: Forget sign in
                    {
                        DAL.Attendance _NewAttendance = new DAL.Attendance();
                        _NewAttendance.EmployeeId = Shared.LoggedInEmployee.Id;
                        _NewAttendance.CalenderId = _Context.Calenders.Where(t => t.Date.Day == DateTime.Now.Day && t.Date.Month == DateTime.Now.Month && t.Date.Year == DateTime.Now.Year).FirstOrDefault().Id;
                        _NewAttendance.CreationDate = DateTime.Now;
                        _NewAttendance.SignOut = SignOut;
                        _NewAttendance.SignOutStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Regular;

                        _Context.Attendances.Add(_NewAttendance);
                    }
                    else
                    {
                        _Attendance.SignOut = SignOut;
                        _Attendance.SignOutStatus = (int)BLL.Shared.Enums.AttendanceSignOutStatus.Regular;
                    }


                    _Context.SaveChanges();
                }

            }

            public static IEnumerable<DAL.Attendance> Load()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Attendances;
            }

            public static void Update(int Id, DateTime SignInDate, DateTime SignOutDate)
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                DAL.Attendance _Obj = _Context.Attendances.Where(a => a.Id == Id).FirstOrDefault();
                _Obj.SignIn = SignInDate;
                _Obj.SignOut = SignOutDate;
                _Context.SaveChanges();
            }

        }
        public class Calender
        {
            public static IEnumerable<DAL.Calender> Load()
            {
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                return _Context.Calenders;
            }

            public static void Initiallize(DateTime StartDate, DateTime EndDate)
            {
                // Insert dayes
                DAL.HRMSContext _Context = new DAL.HRMSContext();
                List<DateTime> dateList = Dayes(StartDate, EndDate).ToList();
                IDictionary<int, string> _Dic = BLL.Shared.Enums.Load<BLL.Shared.Enums.Month>();
                foreach (DateTime item in dateList)
                {
                    DAL.Calender _Calender = new DAL.Calender();
                    if (DayOfWeek.Friday == item.DayOfWeek || DayOfWeek.Saturday == item.DayOfWeek)
                        _Calender.IsWeekEnd = true;
                    else if (DayOfWeek.Monday == item.DayOfWeek || DayOfWeek.Sunday == item.DayOfWeek || DayOfWeek.Thursday == item.DayOfWeek || DayOfWeek.Tuesday == item.DayOfWeek || DayOfWeek.Wednesday == item.DayOfWeek)
                        _Calender.IsWeekEnd = false;
                    _Calender.Date = item;
                    _Calender.Day = item.Day;
                    _Calender.Month = item.Month;
                    _Calender.Year = item.Year;
                    _Calender.DayName = item.DayOfWeek.ToString();
                    _Calender.MonthName = _Dic.Where(a => a.Key == item.Month).FirstOrDefault().Value;
                    _Context.Calenders.Add(_Calender);

                }
                _Context.SaveChanges();
            }

            public static IEnumerable<DateTime> Dayes(DateTime from, DateTime thru)
            {
                for (var day = from.Date; day.Date <= thru.Date; day = day.AddDays(1))
                    yield return day;
            }
        }
    }
}
