import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Loan } from 'src/app/models/Loan';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { LoanService } from '../loan.service';

@Component({
  selector: 'app-loan-detail',
  templateUrl: './loan-detail.component.html',
  styleUrls: ['./loan-detail.component.css']
})
export class LoanDetailComponent implements OnInit {
  Loan:Loan;

  constructor(private loanservice:LoanService,private employeeservice:EmployeeService,
    private securityservice:SecurityService,private translate:TranslateService,private route:ActivatedRoute) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getLaonById()
  }

  getLaonById(){
    this.loanservice.getloanByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
 
     if(res){
       this.Loan=res;

       
     }
    },error=>{
     console.log(error)
    })
 
   }

}
