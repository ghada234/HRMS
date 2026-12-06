import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeExit } from 'src/app/models/EmployeeExit';
import { SecurityService } from 'src/security/security.service';
import { EmployeeExitService } from '../employee-exit.service';

@Component({
  selector: 'app-employee-exit-detail',
  templateUrl: './employee-exit-detail.component.html',
  styleUrls: ['./employee-exit-detail.component.css']
})
export class EmployeeExitDetailComponent implements OnInit {

  emplyeeexit:EmployeeExit;
  constructor(private exitservice:EmployeeExitService,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
   
    this.getEmployeeExitById();

  }

  getEmployeeExitById(){
     
  this.exitservice.getEmployeeExitByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
      console.log(res);
      this.emplyeeexit=res
    }
  },error=>{
    console.log(error)
  })

  }

}
