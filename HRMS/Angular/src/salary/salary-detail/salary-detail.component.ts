import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Salary } from 'src/app/models/Salary';
import { SecurityService } from 'src/security/security.service';
import { SalaryService } from '../salary.service';

@Component({
  selector: 'app-salary-detail',
  templateUrl: './salary-detail.component.html',
  styleUrls: ['./salary-detail.component.css']
})
export class SalaryDetailComponent implements OnInit {

  salary:Salary
  constructor(private salaryservice:SalaryService,private route:ActivatedRoute,private securityservice:SecurityService,private translate:TranslateService,) { }

 
  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getsalaryById();
  }

  getsalaryById(){
    this.salaryservice.getSalaryByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      console.log(res)
this.salary=res;


    })
  }

}
