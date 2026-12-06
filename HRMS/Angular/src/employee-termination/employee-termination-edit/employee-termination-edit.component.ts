import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Termination } from 'src/app/models/Termination';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeTerminationService } from '../employee-termination.service';

@Component({
  selector: 'app-employee-termination-edit',
  templateUrl: './employee-termination-edit.component.html',
  styleUrls: ['./employee-termination-edit.component.css']
})
export class EmployeeTerminationEditComponent implements OnInit {
 
  EditTerminationForm:FormGroup;
  termination:Termination;
  employeeList:EmployeeDetail[];
  constructor(private employeeservice:EmployeeService,private terminationservice:EmployeeTerminationService,private route:ActivatedRoute,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.createTerminationForm();
    this.getMemoById();
    this.getEmployeeList()
  }

  createTerminationForm(){

    this.EditTerminationForm = new FormGroup({
      title: new FormControl('', Validators.required),
      empIds:new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
    
    });
    

}


getMemoById(){
  this.terminationservice.getTerminationByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
      this.termination=res;
      console.log(res)
      this.InitilizeForm();
    }
  })
}
InitilizeForm(){

  this.EditTerminationForm.get('title').reset(this.termination?.title);

  this.EditTerminationForm.get('describtion').reset(this.termination?.describtion);
  this.EditTerminationForm.get('date').reset(new Date (this.termination?.date));
  this.EditTerminationForm.get('empIds').reset(this.termination?.empIds);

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

  this.terminationservice.EditEmployeeTermination(+this.route.snapshot.paramMap.get("id"),this.EditTerminationForm.value).subscribe(res=>{
    if(res){
   this.toastr.success("termination Updated Successfully")
    }
  },error=>{
    this.toastr.error("updating faild")
  })


}
}


