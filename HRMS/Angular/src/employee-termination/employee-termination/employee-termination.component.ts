import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Termination } from 'src/app/models/Termination';
import { SecurityService } from 'src/security/security.service';
import { EmployeeTerminationService } from '../employee-termination.service';

@Component({
  selector: 'app-employee-termination',
  templateUrl: './employee-termination.component.html',
  styleUrls: ['./employee-termination.component.css']
})
export class EmployeeTerminationComponent implements OnInit {
terminationList:Termination[]
  constructor(private terminationService:EmployeeTerminationService,private securityservice:SecurityService,private translate:TranslateService) { 
    this.terminationList=this.terminationService.geterminationlist();
  }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getTerminationList()
  }

  getTerminationList(){
    this.terminationService.getTerminationist().subscribe(res=>{
      if(res){
        console.log(res)
        this.terminationService.settermination(res);
        this.terminationList=this.terminationService.geterminationlist();
      }
    }
)

  }
}