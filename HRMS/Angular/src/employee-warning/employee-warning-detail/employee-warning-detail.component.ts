import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Warning } from 'src/app/models/Warning';
import { SecurityService } from 'src/security/security.service';
import { EmployeeWarningService } from '../employee-warning.service';

@Component({
  selector: 'app-employee-warning-detail',
  templateUrl: './employee-warning-detail.component.html',
  styleUrls: ['./employee-warning-detail.component.css']
})
export class EmployeeWarningDetailComponent implements OnInit {
 warning:Warning;
 employees:EmployeeDetail[];
  constructor(private warningService:EmployeeWarningService,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getWarningById();
    this.getEmployees();
  }

  getWarningById(){
    this.warningService.getWarningByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.warning=res;
        console.log(res)
      }
    })
  }

  getEmployees(){
    this.warningService.getEmployees(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.employees=res;
      }
    },error=>{
      console.log(error)
    })
  }


}
