import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { SalaryPayslip } from 'src/app/models/SalaryPaySlip';
import { ClonerService } from 'src/app/Shared/services/cloner.service';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { SalarypayslipService } from '../salarypayslip.service';

@Component({
  selector: 'app-salarypayslip-detail',
  templateUrl: './salarypayslip-detail.component.html',
  styleUrls: ['./salarypayslip-detail.component.css']
})
export class SalarypayslipDetailComponent implements OnInit {
salary:SalaryPayslip;
salaryforinvoice:SalaryPayslip;
  constructor(private payslipservice:SalarypayslipService,private employeeservice:EmployeeService,
    private securityservice:SecurityService,private translate:TranslateService,private route:ActivatedRoute
    ,private colneservice:ClonerService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getsalaryById();
  }

  getsalaryById(){
    this.payslipservice.getSalaryByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.salary=res;
      }
    })
  }
genertaesalarypayslip(payslip){
this.salaryforinvoice = this.colneservice.deepClone<SalaryPayslip>(payslip);

}


}
