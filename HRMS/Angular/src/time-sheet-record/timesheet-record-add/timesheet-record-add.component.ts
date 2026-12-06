import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Project } from 'src/app/models/Project';
import { Timesheetphase } from 'src/app/models/TimeSheetPhase';
import { EmployeeService } from 'src/employee/employee.service';
import { ProjectService } from 'src/project/project.service';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseService } from 'src/timesheet-phase/timesheet-phase.service';
import { TimesheetRecordService } from '../timesheet-record.service';

@Component({
  selector: 'app-timesheet-record-add',
  templateUrl: './timesheet-record-add.component.html',
  styleUrls: ['./timesheet-record-add.component.css']
})
export class TimesheetRecordAddComponent implements OnInit {
  AddTimesheetForm:FormGroup;
  employeeList:EmployeeDetail[]
  projectList:Project[]
  timephaselist:Timesheetphase[]
  userId:number;
  constructor(private timesheet:TimesheetRecordService,private router:Router,private empservice:EmployeeService,private phaserservice:TimesheetPhaseService,
    private projectservice:ProjectService,private securityservice:SecurityService,private translate:TranslateService
    ) { }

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
    this.CreateTimesheetForm()
    this.getEmployeeList()
    this.getProjectList()
    this.gettimephaseList()
  }

  
  CreateTimesheetForm(){

    this.AddTimesheetForm= new FormGroup({
      date: new FormControl('', Validators.required),
      note: new FormControl('', Validators.required),
      requiredTimeInMinuts: new FormControl('', Validators.required),
      timeSheet_PhaseId: new FormControl('', Validators.required),
      employeeId: new FormControl('', Validators.required),
      projectsId: new FormControl('', Validators.required),
    });

  }

  get  employeeControl() {
    return this.AddTimesheetForm.get('employeeId');
  }
  get  projectControl() {
    return this.AddTimesheetForm.get('projectsId');
  }
  get  phaseControl() {
    return this.AddTimesheetForm.get('timeSheet_PhaseId');
  }

  //get EmployeelIST
  getEmployeeList(){
    this.empservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    },error=>{
      console.log(error)
    })
  }



  getProjectList(){
    this.projectservice.getProjectList().subscribe(res=>{
      if(res){
        this.projectList=res;
      }
    },error=>{
      console.log(error)
    })
  }


  gettimephaseList(){
    this.phaserservice.getimesheetList().subscribe(res=>{
      if(res){
        this.timephaselist=res;
      }
    },error=>{
      console.log(error)
    })
  }



 
  onsubmit(){
    this.AddTimesheetForm.value.addedBy=this.userId;
    this.timesheet.AddTimeSheet_record(this.AddTimesheetForm.value).subscribe(res=>{
      if(res){
        var timesheetList=this.timesheet.getTimeSheet_recordList()
        timesheetList.push(res);
        this.timesheet.setTimeSheet_recordList(timesheetList)
        this.router.navigateByUrl("layout/timesheetrecord");


      }
    })

  }



}
