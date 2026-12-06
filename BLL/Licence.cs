using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Licence
    {

        /// <summary>
        /// End Date Below
        /// </summary>
        static int _Day = 1;
        static int _Month = 12;
        static int _Year = 2018;



















        public static bool Valid()
        {
            if (DateTime.Now.Day >= _Day && DateTime.Now.Month >= _Month && DateTime.Now.Year == _Year)
                return false;
            else
                return true;
        }
    }
}
