import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Complaint } from 'src/app/models/Complaint';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { SecurityService } from 'src/security/security.service';
import { EmployeeComplaintService } from '../employee-complaint.service';

@Component({
  selector: 'app-employee-complaint-detail',
  templateUrl: './employee-complaint-detail.component.html',
  styleUrls: ['./employee-complaint-detail.component.css']
})
export class EmployeeComplaintDetailComponent implements OnInit {

  constructor(private compliantservice:EmployeeComplaintService, private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }
  complaint:Complaint;
  employees:EmployeeDetail[]

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })

    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getMemoById()
    this.getEmployeesofcomplinat();
  }

  getMemoById(){
    this.compliantservice.getEmployeeComplaintByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.complaint=res;
      }
    },error=>{
      console.log(error)
    })
  }

  getEmployeesofcomplinat(){
    this.compliantservice.getEmployees(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      console.log(res)
      this.employees=res;
    },error=>{
      console.log(error)
    })
  }


}
