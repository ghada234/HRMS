import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Contract } from 'src/app/models/Contract';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { JobTitle } from 'src/app/models/JobTitle';
import { Project } from 'src/app/models/Project';
import { ContractService } from 'src/contract/contract.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeService } from '../employee.service';

@Component({
  selector: 'app-employee-detail',
  templateUrl: './employee-detail.component.html',
  styleUrls: ['./employee-detail.component.css']
})
export class EmployeeDetailComponent implements OnInit {
  emploee:EmployeeDetail;
  contracts:Contract[];
  jobtitleList:JobTitle[]
  projectList:Project[]

  constructor(private employeesevice:EmployeeService,private route:ActivatedRoute,private contractservice:ContractService
   ,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    
    this.GetEmployeeDetail(+this.route.snapshot.paramMap.get("id"));
    this.GetContractToEmployee(+this.route.snapshot.paramMap.get("id"));

    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getJibTitlesByEmployeeid();
    this.getprojectsbyEmployeeid()
  }



  //get employee detail

 GetEmployeeDetail( id:number){
  this.employeesevice.getemployeeDetail(id).subscribe(res=>{
    if(res){
      console.log(res);
      this.emploee=res;
    }
  },error=>{
    console.log(error)
  })
 }

 // get contract for every employee
 GetContractToEmployee(id:number){
  this.contractservice.getContractsByEmolyeeId(id).subscribe(res=>{
    if(res){
     
      this.contracts=res;
     
    }
  })
 }
 getJibTitlesByEmployeeid(){
  this.employeesevice.getJobTitleByEmployeeiD(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
      console.log(res)
      this.jobtitleList=res;
    }
  })
}

getprojectsbyEmployeeid(){
  this.employeesevice.getprojectByEmployeeiD(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
      console.log(res)
      this.projectList=res
    }
  })
}

}
