import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Warning } from 'src/app/models/Warning';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeWarningService } from '../employee-warning.service';

@Component({
  selector: 'app-employee-warning',
  templateUrl: './employee-warning.component.html',
  styleUrls: ['./employee-warning.component.css']
})
export class EmployeeWarningComponent implements OnInit {

  warningList:Warning[]

  constructor(private warningservice:EmployeeWarningService,private employeeService:EmployeeService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getWarningList();
  }

  getWarningList(){
    this.warningservice.getWarningList().subscribe(res=>{
      if(res){
        console.log(res)
        this.warningservice.setwarning(res);
        this.warningList=this.warningservice.getwarninglist();
      }
    })
  }

  

}
