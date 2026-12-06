using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class Stations
    {
        public static void Insert(string Name, string Information, string Place)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Station _NewStations = new DAL.Station();

            _NewStations.Name = Name;
            _NewStations.Information = Information;
            _NewStations.Place = Place;
            _NewStations.CreationDate = DateTime.Now;
            _NewStations.AddedBy = Shared.LoggedInEmployee.Id;

            _Context.Stations.Add(_NewStations);
            _Context.SaveChanges();
        }

        public static void Update(int Id, string Name, string Information, string Place)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            DAL.Station _Stations = _Context.Stations.Where(a => a.Id == Id).FirstOrDefault();

            _Stations.Name = Name;
            _Stations.Information = Information;
            _Stations.Place = Place;

            _Context.SaveChanges();
        }

        public static IEnumerable<DAL.Station> Load()
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return _Context.Stations;
        }
        public static bool IsExist(string Name)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Stations.Where(a => a.Name == Name).Count() > 0) ? true : false;
        }
        public static bool IsExist(int Id, string Name)
        {
            DAL.HRMSContext _Context = new DAL.HRMSContext();
            return (_Context.Stations.Where(a => a.Name == Name && a.Id != Id).Count() > 0) ? true : false;
        }
    }
}
