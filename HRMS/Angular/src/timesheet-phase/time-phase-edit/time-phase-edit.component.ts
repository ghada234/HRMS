import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Timesheetphase } from 'src/app/models/TimeSheetPhase';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseService } from '../timesheet-phase.service';

@Component({
  selector: 'app-time-phase-edit',
  templateUrl: './time-phase-edit.component.html',
  styleUrls: ['./time-phase-edit.component.css']
})
export class TimePhaseEditComponent implements OnInit {
  EditTimesheetForm:FormGroup;

  timePhase:Timesheetphase;
  constructor(private timesheet:TimesheetPhaseService,private router:Router,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService,private toastr:ToastrService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateTimesheetForm()
    this.getimesheetbyId(+this.route.snapshot.paramMap.get("id"));
  }

  
  CreateTimesheetForm(){

    this.EditTimesheetForm= new FormGroup({
      name: new FormControl('', Validators.required),
  
    });

  }
  getimesheetbyId(id: number) {
    this.timesheet.gettimesheetid(id).subscribe(res => {
      if (res) {
        this.timePhase = res;
        this.InitalizerForm()
      }
    },error=>{
      console.log(error)
    })

  }
  InitalizerForm(){
    this.EditTimesheetForm.get('name').reset(this.timePhase.name);
  }
onsubmit(){
   this.timesheet.updateTimeSheetPhase(+this.route.snapshot.paramMap.get("id"),this.EditTimesheetForm.value).subscribe
   (res=>{
    if(res){
      this.toastr.success("updated successfully")
      console.log("updated suseesfully")
    }
   },error=>{
this.toastr.error("updating faild")
   })
}

}
