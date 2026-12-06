import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeComplaintService } from '../employee-complaint.service';

@Component({
  selector: 'app-employee-complaint-add',
  templateUrl: './employee-complaint-add.component.html',
  styleUrls: ['./employee-complaint-add.component.css']
})
export class EmployeeComplaintAddComponent implements OnInit {

  ComplaintAddForm:FormGroup;
  employeeList:EmployeeDetail[]
  userId:number;

  constructor(private complaintservice:EmployeeComplaintService, private employeeservice:EmployeeService,private toastr:ToastrService
    ,private router:Router, private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.securityservice.curentUser$.subscribe(res=>{
      if(res){
        this.userId=res.Id;
      }
    })
    this.CreateComplaintForm();
    this.getEmployeeList();
  }

  CreateComplaintForm()
  {
    this.ComplaintAddForm = new FormGroup({
      title: new FormControl('', Validators.required),
      fromEmployeeId: new FormControl(null, Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      empIds: new FormControl(null, Validators.required),
    
    });

  }

  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }
  get  fromemployeeControl() {
    return this.ComplaintAddForm.get('fromEmployeeId');
  }
  get employeeControl() {
    return this.ComplaintAddForm.get('empIds');
  }

  onsubmit(){
    this.ComplaintAddForm.value.addedBy=this.userId;
    this.complaintservice.AddEmployeeComplaint(this.ComplaintAddForm.value).subscribe(res=>{
      if(res){
        var ComlaintList=this.complaintservice.getemplyeecomplaintist();
       ComlaintList.push(res);
        this.complaintservice.setemplyeecomplaintList(ComlaintList);
        this.toastr.success("complaint Added Sucessfully");
        this.router.navigateByUrl("layout/complaint")
        
        
      }
    })
  }





}
