import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Complaint } from 'src/app/models/Complaint';
import { SecurityService } from 'src/security/security.service';
import { EmployeeComplaintService } from '../employee-complaint.service';

@Component({
  selector: 'app-employee-complaint',
  templateUrl: './employee-complaint.component.html',
  styleUrls: ['./employee-complaint.component.css']
})
export class EmployeeComplaintComponent implements OnInit {

  complaintList:Complaint[]
  constructor(private complaintservice:EmployeeComplaintService, private securityservice:SecurityService,private translate:TranslateService) {
    this.complaintList=this.complaintservice.getemplyeecomplaintist();
   }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
   
    this.getComplaitsList()
  }

  getComplaitsList(){
    this.complaintservice.getEmployeeComplaintList().subscribe(res=>{
      if(res){
        this.complaintservice.setemplyeecomplaintList(res);
        this.complaintList=this.complaintservice.getemplyeecomplaintist();
      }
    })

  }

}
