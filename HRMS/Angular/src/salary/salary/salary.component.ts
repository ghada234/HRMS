import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Salary } from 'src/app/models/Salary';
import { SecurityService } from 'src/security/security.service';
import { SalaryService } from '../salary.service';

@Component({
  selector: 'app-salary',
  templateUrl: './salary.component.html',
  styleUrls: ['./salary.component.css']
})
export class SalaryComponent implements OnInit {
salaryList:Salary[]
  constructor(private salaryservice:SalaryService,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getsalaryList();
  }

  getsalaryList(){
    this.salaryservice.getSalaryList().subscribe(res=>{
      if(res){
        this.salaryList=res
      }
    },error=>{
      console.log(error)
    })
  }

}
