import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeMemo } from 'src/app/models/EmployeeMemo';
import { SecurityService } from 'src/security/security.service';
import { EmployeememoService } from '../employeememo.service';

@Component({
  selector: 'app-employeememo-detail',
  templateUrl: './employeememo-detail.component.html',
  styleUrls: ['./employeememo-detail.component.css']
})
export class EmployeememoDetailComponent implements OnInit {
  memo:EmployeeMemo
  employees:EmployeeDetail[]

  constructor(private memoservice:EmployeememoService,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getMemoById()
    this.getEmployees()
  }



  getMemoById(){
    this.memoservice.getEmployeeMemoByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.memo=res;
      }
    },error=>{
      console.log(error)
    })
  }
  getEmployees(){
    this.memoservice.getEmployees(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      this.employees=res

    },error=>{
      console.log(error)
    })
  }
 
}
