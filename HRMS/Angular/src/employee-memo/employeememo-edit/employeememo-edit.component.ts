import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeMemo } from 'src/app/models/EmployeeMemo';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeememoService } from '../employeememo.service';

@Component({
  selector: 'app-employeememo-edit',
  templateUrl: './employeememo-edit.component.html',
  styleUrls: ['./employeememo-edit.component.css']
})
export class EmployeememoEditComponent implements OnInit {


  EditMemoForm:FormGroup;
  Memo:EmployeeMemo;
  employeeList:EmployeeDetail[];

  constructor(private employeeservice:EmployeeService,private memoservice:EmployeememoService,private route:ActivatedRoute,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { }



  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateMemoForm();
    this.getEmployeeList();
    this.getMemoById();
  }


  CreateMemoForm()
  {
    this.EditMemoForm = new FormGroup({
      title: new FormControl('', Validators.required),
      fromEmployeeId: new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      empIds: new FormControl('', Validators.required),
    
    });

  }

  InitilizeForm(){

    this.EditMemoForm.get('title').reset(this.Memo?.title);
    this.EditMemoForm.get('fromEmployeeId').reset(this.Memo?.fromEmployeeId);
    this.EditMemoForm.get('describtion').reset(this.Memo?.describtion);
    this.EditMemoForm.get('date').reset(new Date (this.Memo?.date));
    this.EditMemoForm.get('empIds').reset(this.Memo?.empIds);

  }
  

  getMemoById(){
    this.memoservice.getEmployeeMemoByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.Memo=res;
        console.log(res)
        this.InitilizeForm();
      }
    })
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

    this.memoservice.EditEmployeeMemo(+this.route.snapshot.paramMap.get("id"),this.EditMemoForm.value).subscribe(res=>{
      if(res){
     this.toastr.success("Memo Updated Successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })


  }


}
