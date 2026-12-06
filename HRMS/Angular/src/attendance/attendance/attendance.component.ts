import { AfterViewInit, Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Attendance } from 'src/app/models/Attendance';
import { AttendanceParms } from 'src/app/models/AttendanceParams';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { AttendanceService } from '../attendance.service';

declare var $:any;

@Component({
  selector: 'app-attendance',
  templateUrl: './attendance.component.html',
  styleUrls: ['./attendance.component.css']
})

export class AttendanceComponent implements OnInit ,AfterViewInit{

  constructor(private Empservice:EmployeeService,private securityservice:SecurityService,private translate:TranslateService
    ,private attendanceservice:AttendanceService
    ) { 

      this.attendanceParams=this.attendanceservice.getattendanceParams();
    }

    attendanceParams:AttendanceParms;
    attendanceList:Attendance[]
  selectedDate: Date=new Date();
  empList:EmployeeDetail[]
  selectedEmp:number=1


  ngAfterViewInit(): void {
    // Initialize the datepicker
    // $('#datepicker').datepicker({
    //   format: 'mm/yyyy',
    //   startView: 'months',
    //   minViewMode: 'months'
    // }).on('changeDate', (e) => this.onDateSelected(e));
  }


  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getEmployeeList()
    this.GetattendanceByMnonthEmpid()
  }


  onDateSelected(event): void {
    if (this.selectedDate) {
      console.log(event)
      const selectedMonth = event.getMonth()+1; // Add 1 because months are zero-based
      const selectedYear = event.getFullYear();
console.log(selectedMonth)

console.log(selectedYear)
const params=this.attendanceservice.getattendanceParams()
      params.month=selectedMonth;
      params.year=selectedYear;
      this.attendanceservice.setAttendanceparams(params)
      this.GetattendanceByMnonthEmpid()
      
    }
  }

  getEmployeeList(){
    this.Empservice.getEmployees().subscribe(res=>{
      if(res){
        this.empList=res
      }
    },error=>{
      console.log(error)
    })
  }

  onEmployeeSelected(event){
  
    console.log(event)
    const params=this.attendanceservice.getattendanceParams()
      params.employeeId=event
     
      this.attendanceservice.setAttendanceparams(params)
      this.GetattendanceByMnonthEmpid()

  }
  GetattendanceByMnonthEmpid(){
    this.attendanceservice.getAttendanceByMonthEmpid().subscribe(res=>{
      if(res){
        console.log("this is attendance")
        this.attendanceList=res
        console.log(res)
      }
    })
  }
}
