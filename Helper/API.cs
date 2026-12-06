using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Text.RegularExpressions;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Xml;
using System.Security.Cryptography;
using System.Reflection;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Data.OleDb;
using System.Data.Common;
using System.Net;
using System.Diagnostics;
using System.Net.Mail;
using System.Net.Mime;
using System.ComponentModel;
using System.Dynamic;
using System.Threading;
using System.Security;

namespace Helper
{

    public class API
    {

        public enum Code
        {
            Success = 200,
            Exception = 400,
            Error = 422,
        }
        public static Object Error(string Message)
        {
            Object _Returned = new
            {
                Code = Code.Error,
                Status = false,
                Message = Message,
                Result = string.Empty,
            };
            return _Returned;
        }
        public static Object Exception(string Message)
        {
            Object _Returned = new
            {
                Code = Code.Exception,
                Status = false,
                Message = Message,
                Result = string.Empty,
            };
            return _Returned;
        }
        public static Object Success(Object Data)
        {
            Object _Returned = new
            {
                Code = Code.Success,
                Status = true,
                Message = "Success",
                Result = Data,
            };
            return _Returned;
        }
    }

}
