

import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseService } from '../timesheet-phase.service';

@Component({
  selector: 'app-timesheet-phase-add',
  templateUrl: './timesheet-phase-add.component.html',
  styleUrls: ['./timesheet-phase-add.component.css']
})
export class TimesheetPhaseAddComponent implements OnInit {

  constructor(private timesheet:TimesheetPhaseService,private router:Router, private securityservice:SecurityService,private translate:TranslateService) { }
  AddTimesheetForm:FormGroup;
  userId:number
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
    this.CreateTimesheetForm();
  }

  CreateTimesheetForm(){

    this.AddTimesheetForm= new FormGroup({
      name: new FormControl('', Validators.required),
  
    });

  }


    
  onsubmit(){
    this.AddTimesheetForm.value.addedBy=this.userId;
    this.timesheet.AddTimeSheet_Phase(this.AddTimesheetForm.value).subscribe(res=>{
      if(res){
        var timesheetList=this.timesheet.getTimeSheet_PhaseList();
        timesheetList.push(res);
        this.timesheet.setTimeSheet_PhaseList(timesheetList)
        this.router.navigateByUrl("layout/timesheetphase");


      }
    })

  }

}



