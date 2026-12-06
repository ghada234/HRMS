import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeOfTheMonth } from 'src/app/models/EmployeeOfMonth';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseDetailComponent } from 'src/timesheet-phase/timesheet-phase-detail/timesheet-phase-detail.component';
import { EmployeeOfTheMontService } from '../employee-of-the-mont.service';

@Component({
  selector: 'app-employee-of-month',
  templateUrl: './employee-of-month.component.html',
  styleUrls: ['./employee-of-month.component.css']
})
export class EmployeeOfMonthComponent implements OnInit {
employeeList:EmployeeDetail[]
userId:number;
  constructor(private Empservice:EmployeeService,private translate:TranslateService,private securityservice:SecurityService
   , private empofmonthservice:EmployeeOfTheMontService,private toastr:ToastrService
    ) { }

  ngOnInit(): void {

    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })

  this.getEmployeeList();

  this.securityservice.curentUser$.subscribe(res=>{
    if(res){
      this.userId=res.Id;
    }
  })

  }
  getEmployeeList(){
    this.Empservice.getEmployees().subscribe(res=>{

      if(res){
        this.employeeList=res;
      }


    },error=>{
      console.log(error)
    })
  }

  isSmallDevice() {
    return window.innerWidth <= 768; // Adjust the width breakpoint as needed
  }

  AddToEmpMonth(id){
   var empoofmonth=new EmployeeOfTheMonth();
   empoofmonth.addedBy=this.userId;
   empoofmonth.toEmployeeId=id
this.empofmonthservice.AddEmployeeOfMonth(empoofmonth).subscribe(res=>{

  if(res){
  this.toastr.success("Emp oF Month Added Successfully")
  }
}

);

  }


}
