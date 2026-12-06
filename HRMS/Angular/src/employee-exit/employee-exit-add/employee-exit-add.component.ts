import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { ExitType } from 'src/app/models/Enum/ExitType';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeExitService } from '../employee-exit.service';

@Component({
  selector: 'app-employee-exit-add',
  templateUrl: './employee-exit-add.component.html',
  styleUrls: ['./employee-exit-add.component.css']
})
export class EmployeeExitAddComponent implements OnInit {

  constructor(private exitservice:EmployeeExitService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  AddExitForm: FormGroup;
  userId:number;
  // dropdownOptions = [
  //   { label: 'Option 1', value: 'option1' },
  //   { label: 'Option 2', value: 'option2' },
  //   // ... add more options
  // ];


employeeList:EmployeeDetail[];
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
   
    this.createaddExitForm()
    this.getEmployeeList()
  }

  createaddExitForm() {


    this.AddExitForm = new FormGroup({
      type: new FormControl('', Validators.required),
      employeeId: new FormControl(null, Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      isConductedInterview :new FormControl(true, Validators.required)
    });

   
  }

  get employeeControl() {
    return this.AddExitForm.get('employeeId');
  }
  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }

  onsubmit(){
    this.AddExitForm.value.addedBy=this.userId;
    console.log(this.AddExitForm.value)

    this.exitservice.AddEmployeeExit(this.AddExitForm.value).subscribe(res=>{
      if(res){
        var existList=this.exitservice.getemplyeeexitlis();
        existList.push(res);
        this.exitservice.setemplyeeexitlist(existList);
        this.toastr.success("Employee Exit Added Successfully")
        this.router.navigateByUrl("layout/employeexit");

      }
    })
   
  
    
  }

  //get exit Type values

  getExitTypeValues(): ExitType[] {

   
var exittypes=Object.values(ExitType).filter(value => typeof value === 'number') as ExitType[];

return exittypes
    
   
  }
getExitTypeLabel(exitType: ExitType): string {
  return ExitType[exitType];
}

}
