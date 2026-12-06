import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Loan } from 'src/app/models/Loan';
import { EmployeeExitService } from 'src/employee-exit/employee-exit.service';
import { SecurityService } from 'src/security/security.service';
import { LoanService } from '../loan.service';

@Component({
  selector: 'app-loan',
  templateUrl: './loan.component.html',
  styleUrls: ['./loan.component.css']
})
export class LoanComponent implements OnInit {

  constructor(private loanservice:LoanService,private router:Router,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService) { }
loanList:Loan[];
  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getloanList()
  }

  getloanList(){
    this.loanservice.getLoanList().subscribe(res=>{
      if(res){
this.loanList=res
      }
    },error=>{
      console.log(error)
    })
  }

}
