import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Warning } from 'src/app/models/Warning';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeWarningService } from '../employee-warning.service';

@Component({
  selector: 'app-employee-warning-edit',
  templateUrl: './employee-warning-edit.component.html',
  styleUrls: ['./employee-warning-edit.component.css']
})
export class EmployeeWarningEditComponent implements OnInit {

  EditWarnignForm:FormGroup;
  Warning:Warning;
  employeeList:EmployeeDetail[];

  constructor(private employeeservice:EmployeeService,private warningservice:EmployeeWarningService,private route:ActivatedRoute,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })

    this.createWarningForm();
    this.getWarningById();
    this.getEmployeeList()
  }

  createWarningForm(){

    this.EditWarnignForm = new FormGroup({
      title: new FormControl('', Validators.required),
      empIds:new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
    
    });

  


  }

  getWarningById(){
    this.warningservice.getWarningByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.Warning=res;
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

  InitilizeForm(){
    this.EditWarnignForm.get('title').reset(this.Warning?.title);
    this.EditWarnignForm.get('empIds').reset(this.Warning?.empIds);
    this.EditWarnignForm.get('describtion').reset(this.Warning?.describtion);
    this.EditWarnignForm.get('date').reset(new Date (this.Warning?.date));
   

  }

  onsubmit(){

    this.warningservice.EditWarning(+this.route.snapshot.paramMap.get("id"),this.EditWarnignForm.value).subscribe(res=>{
      if(res){
     this.toastr.success("Warning Updated Successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })


  }
  



}
