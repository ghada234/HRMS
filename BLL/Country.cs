using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{

    public class Country
    {
        public static IEnumerable<DAL.Country> Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Countries;
        }
    }
}
