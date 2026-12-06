import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Complaint } from 'src/app/models/Complaint';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeComplaintRoutingModule } from '../employee-complaint-routing.module';
import { EmployeeComplaintService } from '../employee-complaint.service';

@Component({
  selector: 'app-employee-complaint-edit',
  templateUrl: './employee-complaint-edit.component.html',
  styleUrls: ['./employee-complaint-edit.component.css']
})
export class EmployeeComplaintEditComponent implements OnInit {

  EditComplaintForm:FormGroup;
  complaint:Complaint;
  employeeList:EmployeeDetail[];

  constructor(private employeeservice:EmployeeService,private complaintservice:EmployeeComplaintService,private route:ActivatedRoute,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) {


   }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateComplaintForm();
    this.getEmployeeList();
    this.getComplaintById();
    
  }

  CreateComplaintForm()
  {
    this.EditComplaintForm = new FormGroup({
      title: new FormControl('', Validators.required),
      fromEmployeeId: new FormControl(null, Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      empIds: new FormControl(null, Validators.required),
    
    });

  }

  getComplaintById(){
    this.complaintservice.getEmployeeComplaintByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.complaint=res;
        console.log(res)
        this.InitilizeForm();
      }
    })
  }

  InitilizeForm(){

    this.EditComplaintForm.get('title').reset(this.complaint?.title);
    this.EditComplaintForm.get('fromEmployeeId').reset(this.complaint?.fromEmployeeId);
    this.EditComplaintForm.get('describtion').reset(this.complaint?.describtion);
    this.EditComplaintForm.get('date').reset(new Date (this.complaint?.date));
    this.EditComplaintForm.get('empIds').reset(this.complaint?.empIds);

  }


  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;

      }
    },error=>{
      console.log(error)
    })
  }


  onsubmit(){

    this.complaintservice.EditEmployeeComplaint(+this.route.snapshot.paramMap.get("id"),this.EditComplaintForm.value).subscribe(res=>{
      if(res){
     this.toastr.success("Complaint Updated Successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })




  }
  get  fromemployeeControl() {
    return this.EditComplaintForm.get('fromEmployeeId');
  }
  get employeeControl() {
    return this.EditComplaintForm.get('empIds');
  }

}
