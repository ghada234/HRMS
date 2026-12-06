import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { SalaryPayslip } from 'src/app/models/SalaryPaySlip';
import { SecurityService } from 'src/security/security.service';
import { SalarypayslipService } from '../salarypayslip.service';

@Component({
  selector: 'app-salarypayslip',
  templateUrl: './salarypayslip.component.html',
  styleUrls: ['./salarypayslip.component.css']
})
export class SalarypayslipComponent implements OnInit {

  salarypayslipList:SalaryPayslip[]
  constructor(private payslipservice:SalarypayslipService,private router:Router,
    private securityservice:SecurityService,private translate:TranslateService) { }


  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getsalaryList();
  }

  getsalaryList(){
    this.payslipservice.getSalaryList().subscribe(res=>{
      if(res){
        this.salarypayslipList=res;
        console.log(res)
      }
    })
  }

}
