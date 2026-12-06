import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeExit } from 'src/app/models/EmployeeExit';
import { ExitType } from 'src/app/models/Enum/ExitType';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeExitService } from '../employee-exit.service';

@Component({
  selector: 'app-employee-exit-edit',
  templateUrl: './employee-exit-edit.component.html',
  styleUrls: ['./employee-exit-edit.component.css']
})
export class EmployeeExitEditComponent implements OnInit {

  editExitFrom:FormGroup;
  constructor(private route:ActivatedRoute,private exitService:EmployeeExitService,private employeesevice:EmployeeService
    ,private toastr:ToastrService,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  Exit:EmployeeExit;
  employeeList:EmployeeDetail[];
  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
   
    this.createeditExitForm()
    
    this.getEmployeeList()
    this.getExitById()
  }


  createeditExitForm() {


    this. editExitFrom = new FormGroup({
      type: new FormControl('', Validators.required),
      employeeId: new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      isConductedInterview:new FormControl(true, Validators.required)
    });


  }
  getExitById(){
   this.exitService.getEmployeeExitByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{

    if(res){
      this.Exit=res;
      this.InitilizeForm()
    }
   },error=>{
    console.log(error)
   })

  }

  InitilizeForm(){
    this.editExitFrom.get('type').reset(this.Exit?.type);
    this.editExitFrom.get('employeeId').reset(this.Exit?.employeeId);
    this.editExitFrom.get('describtion').reset(this.Exit?.describtion);
    this.editExitFrom.get('date').reset(new Date (this.Exit?.date));
    this.editExitFrom.get('isConductedInterview').reset(this.Exit?.isConductedInterview);

  }

  getEmployeeList(){
    this.employeesevice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }
  getExitTypeLabel(exitType: ExitType): string {
    return ExitType[exitType];
  }
  getExitTypeValues(): ExitType[] {

   
    var exittypes=Object.values(ExitType).filter(value => typeof value === 'number') as ExitType[];
    
    return exittypes
        
       
      }
  onsubmit(){
    this.exitService.EditEmployeeExit(+this.route.snapshot.paramMap.get("id"),this.editExitFrom.value).subscribe(res=>{
      if(res){
     this.toastr.success("Exit Updated Successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })

  }

}
