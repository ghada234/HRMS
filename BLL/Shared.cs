using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;

namespace BLL
{
    public static class SessionExtensions
    {
        /// <summary>
        /// Sets an int value in the <see cref="ISession"/>.
        /// </summary>
        /// <param name="session">The <see cref="ISession"/>.</param>
        /// <param name="key">The key to assign.</param>
        /// <param name="value">The value to assign.</param>
        public static void SetInt32(this ISession session, string key, int value)
        {
            var bytes = new byte[]
            {
                (byte)(value >> 24),
                (byte)(0xFF & (value >> 16)),
                (byte)(0xFF & (value >> 8)),
                (byte)(0xFF & value)
            };
            session.Set(key, bytes);
        }

        /// <summary>
        /// Gets an int value from <see cref="ISession"/>.
        /// </summary>
        /// <param name="session">The <see cref="ISession"/>.</param>
        /// <param name="key">The key to read.</param>
        public static int? GetInt32(this ISession session, string key)
        {
            var data = session.Get(key);
            if (data == null || data.Length < 4)
            {
                return null;
            }
            return data[0] << 24 | data[1] << 16 | data[2] << 8 | data[3];
        }

        /// <summary>
        /// Sets a <see cref="string"/> value in the <see cref="ISession"/>.
        /// </summary>
        /// <param name="session">The <see cref="ISession"/>.</param>
        /// <param name="key">The key to assign.</param>
        /// <param name="value">The value to assign.</param>
        public static void SetString(this ISession session, string key, string value)
        {
            session.Set(key, Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        /// Gets a string value from <see cref="ISession"/>.
        /// </summary>
        /// <param name="session">The <see cref="ISession"/>.</param>
        /// <param name="key">The key to read.</param>
        public static string? GetString(this ISession session, string key)
        {
            var data = session.Get(key);
            if (data == null)
            {
                return null;
            }
            return Encoding.UTF8.GetString(data);
        }

        /// <summary>
        /// Gets a byte-array value from <see cref="ISession"/>.
        /// </summary>
        /// <param name="session">The <see cref="ISession"/>.</param>
        /// <param name="key">The key to read.</param>
        public static byte[]? Get(this ISession session, string key)
        {
            session.TryGetValue(key, out var value);
            return value;
        }
    }
    public static class SessionHelper
    {
        public static void SetObjectInSession(this Microsoft.AspNetCore.Http.ISession session, string key, object value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }
        public static T GetCustomObjectFromSession<T>(this Microsoft.AspNetCore.Http.ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }

        public static void SetBoolean(this Microsoft.AspNetCore.Http.ISession session, string key, bool value)
        {
            session.Set(key, BitConverter.GetBytes(value));
        }

        public static bool? GetBoolean(this Microsoft.AspNetCore.Http.ISession session, string key)
        {
            var data = session.Get(key);
            if (data == null)
            {
                return null;
            }
            return BitConverter.ToBoolean(data, 0);
        }

        public static void SetDouble(this Microsoft.AspNetCore.Http.ISession session, string key, double value)
        {
            session.Set(key, BitConverter.GetBytes(value));
        }

        public static double? GetDouble(this Microsoft.AspNetCore.Http.ISession session, string key)
        {
            var data = session.Get(key);
            if (data == null)
            {
                return null;
            }
            return BitConverter.ToDouble(data, 0);
        }
    }
    public class Shared
    {
        private static readonly IHttpContextAccessor _httpContextAccessor = new HttpContextAccessor();
        public static DAL.Employee LoggedInEmployee
        {
            get => _httpContextAccessor.HttpContext.Session.GetCustomObjectFromSession<DAL.Employee>(BLL.Config._ProjectName + "_" + "_Employee");
            set => _httpContextAccessor.HttpContext.Session.SetObjectInSession(BLL.Config._ProjectName + "_" + "_Employee", value);
        }
        public class Enums
        {
            public enum BadgeType
            {
                Team_Player = 1,
                Creative = 2,
                Expert = 3,
                Strategist = 4,
                Cooperative = 5,
            }

            public enum Gender
            {
                Male = 1,
                Female = 2,
            }

            public enum AttendanceSignInStatus
            {
                Regular = 1,
                Casual = 2,
                Meeting = 3,
            }

            public enum AttendanceSignOutStatus
            {
                Regular = 1,
                Casual = 2,
                Meeting = 3,
            }

            public enum AttendanceLeaveDuration
            {
                FullDay = 1,
                HalfDay = 2,
                Hourly = 3,
            }
            public enum CalenderType
            {
                WorkingDay = 1,
                WeekEnd = 2,
                Vacation = 3,
            }
            public enum AssignmentPriorty
            {
                Low = 1,
                Medium = 2,
                High = 3,
                Critical = 4,
            }

            public enum ContractType
            {
                Contractual = 1,
                probationary = 2,
                Permenant = 3,
            }

            public enum ExitType
            {
                Resignation = 1,
                Retirement = 2,
                End_of_Contract = 3,
                End_of_Project = 4,
                Dismissal = 5,
                Layoff = 6,
                Termination_by_Mutual_Agreement = 7,
                End_of_Temporary_Appointment = 8,
                Death = 9,
                Abadonment = 10,
                //Forced_Resignation = 11,
            }
            public enum CurruncyType
            {
                Pound = 1,
                Dollar = 2,
            }
            public enum MartialStatus
            {
                Single = 1,
                Married = 2,
                Divorced = 3,
                Separated = 4,
                In_A_Relationship = 5,
                Engaged = 6,
            }

            public enum HRModule
            {
                // Payroll
                Salary = 1,
                Commission = 2,
                Loan = 3,
                Deduction = 4,
                Bouns = 5,
                //Timesheet
                Calender = 6,
                Attendance = 7,
                Phase = 8,
                Project = 9,

            }
            public enum Month
            {
                January = 1,
                February = 2,
                March = 3,
                April = 4,
                May = 5,
                June = 6,
                July = 7,
                August = 8,
                September = 9,
                October = 10,
                November = 11,
                December = 12,
            }
            public static bool Has(System.Enum type, int value)
            {
                try
                {
                    return (((int)(object)type & (int)(object)value) == (int)(object)value);
                }
                catch
                {
                    return false;
                }
            }
            public static bool Is(System.Enum type, int value)
            {
                try
                {
                    return (int)(object)type == (int)(object)value;
                }
                catch
                {
                    return false;
                }
            }
            public static IDictionary<int, string> Load<TEnum>() where TEnum : struct
            {
                var enumerationType = typeof(TEnum);
                if (!enumerationType.IsEnum)
                    throw new ArgumentException("Enumeration type is expected.");
                var dictionary = new Dictionary<int, string>();
                foreach (int value in Enum.GetValues(enumerationType))
                {
                    var name = Enum.GetName(enumerationType, value);
                    dictionary.Add(value, name);
                }
                return dictionary;
            }

        }
    }
}