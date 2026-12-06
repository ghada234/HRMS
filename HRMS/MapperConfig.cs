using AutoMapper;

namespace HRMS
{
    public class MapperConfig
    {
        public static Mapper InitializeAutomapperEmployee()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Employee, DTO.Employee>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperPermission()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Permission, DTO.Permission>()
                    .ForMember(x => x.menuItemName, cd => cd.MapFrom(map => map.MenuItems.Title))
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => map.ToEmployee.FirstName))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => map.ToEmployee.MiddleName))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => map.ToEmployee.LastName))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));

            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperMenuItem()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.MenuItem, DTO.MenuItem>();
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperJobTitle()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.JobTitle, DTO.JobTitle>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperContract()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Contract, DTO.Contract>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => map.Employee.FirstName))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => map.Employee.MiddleName))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => map.Employee.LastName))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty))
                    .ForMember(x => x.StationsName, cd => cd.MapFrom(map => map.Stations.Name))
                    .ForMember(x => x.DepartmentName, cd => cd.MapFrom(map => map.Department.Name))
                    .ForMember(x => x.JobTitleName, cd => cd.MapFrom(map => map.JobTitle.Name));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperCountry()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Country, DTO.Country>();

            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperDepartment()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Department, DTO.Department>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty))
                    .ForMember(x => x.StationsName, cd => cd.MapFrom(map => (map.Stations != null) ? map.Stations.Name : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperStation()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Station, DTO.Station>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperProject()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Project, DTO.Project>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperTimeSheet_Record()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.TimeSheet_Record, DTO.TimeSheet_Record>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.TimeSheet_PhaseName, cd => cd.MapFrom(map => (map.TimeSheetPhase != null) ? map.TimeSheetPhase.Name : string.Empty))
                    .ForMember(x => x.TimeSheet_ProjectName, cd => cd.MapFrom(map => (map.Projects != null) ? map.Projects.Name : string.Empty))
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper InitializeAutomapperTimeSheet_Phase()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.TimeSheet_Phase, DTO.TimeSheet_Phase>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Compilaint()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Complaint, DTO.Complaint>()
                    .ForMember(x => x.FromEmployeeFirstName, cd => cd.MapFrom(map => (map.FromEmployee != null) ? map.FromEmployee.FirstName : string.Empty))
                    .ForMember(x => x.FromEmployeeMiddleName, cd => cd.MapFrom(map => (map.FromEmployee != null) ? map.FromEmployee.MiddleName : string.Empty))
                    .ForMember(x => x.FromEmployeeLastName, cd => cd.MapFrom(map => (map.FromEmployee != null) ? map.FromEmployee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));

            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Exit()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.EmployeeExit, DTO.EmployeeExit>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Memo()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Memo, DTO.Memo>()
                    .ForMember(x => x.FromEmployeeFirstName, cd => cd.MapFrom(map => (map.FromEmployee != null) ? map.FromEmployee.FirstName : string.Empty))
                    .ForMember(x => x.FromEmployeeMiddleName, cd => cd.MapFrom(map => (map.FromEmployee != null) ? map.FromEmployee.MiddleName : string.Empty))
                    .ForMember(x => x.FromEmployeeLastName, cd => cd.MapFrom(map => (map.FromEmployee != null) ? map.FromEmployee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Termination()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Termination, DTO.Termination>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Warning()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Warning, DTO.Warning>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }

        public static Mapper EmployeeOfTheMonth()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.EmployeeOfTheMonth, DTO.EmployeeOfTheMonth>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.ToEmployee!= null) ? map.ToEmployee.LastName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty))
                 .ForMember(x => x.PhotoPath, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.PhotoPath : string.Empty))
                .ForMember(x => x.Email, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.Email : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Badges_Employee()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Badges_Employee, DTO.Badges_Employee>()
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.ToEmployee!= null) ? map.ToEmployee.LastName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty))
                   .ForMember(x => x.PhotoPath, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.PhotoPath : string.Empty))
                 .ForMember(x => x.Email, cd => cd.MapFrom(map => (map.ToEmployee != null) ? map.ToEmployee.Email : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }
        public static Mapper Attendance()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Attendance, DTO.Attendance>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty));
                 


            });
            var mapper = new Mapper(config);
            return mapper;
        }


        /// <summary>
        /// // SALAry
        /// </summary>

        public static Mapper Salary()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.SalaryDetail, DTO.SalaryDetail>();
                cfg.CreateMap<DAL.Salary, DTO.Salary>()
           .ForMember(dest => dest.SalaryDetails, opt => opt.MapFrom(src => src.SalaryDetails));
            });


      
            var mapper = new Mapper(config);
            return mapper;
        }





        public static Mapper SalaryDetail()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.SalaryDetail, DTO.SalaryDetail>();
                //.ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                //.ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                //.ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty));



            });
            var mapper = new Mapper(config);
            return mapper;
        }

        public static Mapper SalaryDetailrev()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DTO.SalaryDetail, DAL.SalaryDetail>();
                //.ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                //.ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                //.ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty));



            });
            var mapper = new Mapper(config);
            return mapper;
        }

        /// <summary>
        /// // SALAryPaylups
        /// </summary>

        public static Mapper SalaryPaySlip()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.SalaryItem, DTO.SalaryItem>();
                cfg.CreateMap<DAL.SalaryPayslip, DTO.SalaryPayslip>().ForMember(dest => dest.SalaryItems, opt => opt.MapFrom(src => src.SalaryItems))



                 .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty))
                  .ForMember(x => x.EmployeeEmail, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.Email : string.Empty))
                .ForMember(x => x.EmployeeMobile, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MobileNumber : string.Empty))
                .ForMember(x => x.EmployeeAddress, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.Address : string.Empty));

            });



            var mapper = new Mapper(config);
            return mapper;
        }


        public static Mapper SalaryItem()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.SalaryItem, DTO.SalaryItem>();
               


            });
            var mapper = new Mapper(config);
            return mapper;
        }

        public static Mapper SalaryItemRev()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DTO.SalaryItem, DAL   .SalaryItem>();



            });
            var mapper = new Mapper(config);
            return mapper;
        }
        /// <summary>
        /// // SALAryPaylups
        /// </summary>
      


        public static Mapper Loan()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Loan, DTO.Loan>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }


        public static Mapper Comission()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Commission, DTO.Commission>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }

        public static Mapper Deducation()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Deduction, DTO.Deduction>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }


        public static Mapper Bonus()
        {
            //Provide all the Mapping Configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DAL.Bonu, DTO.Bonus>()
                    .ForMember(x => x.EmployeeFirstName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.FirstName : string.Empty))
                    .ForMember(x => x.EmployeeMiddleName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.MiddleName : string.Empty))
                    .ForMember(x => x.EmployeeLastName, cd => cd.MapFrom(map => (map.Employee != null) ? map.Employee.LastName : string.Empty))
                    .ForMember(x => x.AddedByFirstName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.FirstName : string.Empty))
                    .ForMember(x => x.AddedByMiddleName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.MiddleName : string.Empty))
                    .ForMember(x => x.AddedByLastName, cd => cd.MapFrom(map => (map.AddedByNavigation != null) ? map.AddedByNavigation.LastName : string.Empty));
            });
            var mapper = new Mapper(config);
            return mapper;
        }


    }
}
