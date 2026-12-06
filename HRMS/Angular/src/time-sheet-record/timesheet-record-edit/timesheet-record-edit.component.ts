import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Project } from 'src/app/models/Project';
import { Timesheetphase } from 'src/app/models/TimeSheetPhase';
import { TimeSheetRecord } from 'src/app/models/TimeSheetRecord';
import { EmployeeService } from 'src/employee/employee.service';
import { ProjectService } from 'src/project/project.service';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseService } from 'src/timesheet-phase/timesheet-phase.service';
import { TimesheetRecordService } from '../timesheet-record.service';

@Component({
  selector: 'app-timesheet-record-edit',
  templateUrl: './timesheet-record-edit.component.html',
  styleUrls: ['./timesheet-record-edit.component.css']
})
export class TimesheetRecordEditComponent implements OnInit {
  EditTimesheetForm:FormGroup;
  employeeList:EmployeeDetail[]
  projectList:Project[]
  timephaselist:Timesheetphase[]
  timeRecord:TimeSheetRecord
  constructor(private timesheet:TimesheetRecordService,private router:Router,private empservice:EmployeeService,private phaserservice:TimesheetPhaseService,
    private projectservice:ProjectService,private route:ActivatedRoute,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateTimesheetForm();
    this.getimesheetbyId(+this.route.snapshot.paramMap.get("id"));
    this.getEmployeeList()
    this.getProjectList()
    this.gettimephaseList()
  }


  CreateTimesheetForm(){

    this.EditTimesheetForm= new FormGroup({
      date: new FormControl('', Validators.required),
      note: new FormControl('', Validators.required),
      requiredTimeInMinuts: new FormControl('', Validators.required),
      timeSheet_PhaseId: new FormControl('', Validators.required),
      employeeId: new FormControl('', Validators.required),
      projectsId: new FormControl('', Validators.required),
    });

  }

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


  getimesheetbyId(id: number) {
    this.timesheet.gettimesheetid(id).subscribe(res => {
      if (res) {
        this.timeRecord = res;
        this.InitalizerForm()
      }
    },error=>{
      console.log(error)
    })

  }

  InitalizerForm(){
    // reset(new Date(this.employee?.birthDate))
    this.EditTimesheetForm.get('date').reset(new Date(this.timeRecord?.date));
    this.EditTimesheetForm.get('note').reset(this.timeRecord.note);
    this.EditTimesheetForm.get('requiredTimeInMinuts').reset(this.timeRecord.requiredTimeInMinuts);
    this.EditTimesheetForm.get('timeSheet_PhaseId').reset(this.timeRecord.timeSheet_PhaseId);
    this.EditTimesheetForm.get('employeeId').reset(this.timeRecord.employeeId);
    this.EditTimesheetForm.get('projectsId').reset(this.timeRecord.projectsId);
  }

  onsubmit(){

    console.log(this.EditTimesheetForm.value)
    this.timesheet.EditTimeSheet_record(+this.route.snapshot.paramMap.get("id"),this.EditTimesheetForm.value).subscribe(res=>{
      if(res){
        
        this.toastr.success("TimeSheet Record Updated Successfuly");
        // console.log("updated succesfull")
      }
    },error=>{
      console.log(error)
    })
    
  }

}
