import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Termination } from 'src/app/models/Termination';
import { SecurityService } from 'src/security/security.service';
import { EmployeeTerminationService } from '../employee-termination.service';

@Component({
  selector: 'app-employee-termination-detail',
  templateUrl: './employee-termination-detail.component.html',
  styleUrls: ['./employee-termination-detail.component.css']
})
export class EmployeeTerminationDetailComponent implements OnInit {

  constructor(private terminationService:EmployeeTerminationService,private route:ActivatedRoute
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  termination:Termination;
  employees:EmployeeDetail[];
  ngOnInit(): void {

    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getTerminationById()
    this.getEmployees()
  }

  getTerminationById(){
    this.terminationService.getTerminationByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.termination=res
      }
    },error=>{
      console.log(error)
    })
  }

  getEmployees(){
    this.terminationService.getEmployees(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.employees=res;
      }
    })
  }

}
