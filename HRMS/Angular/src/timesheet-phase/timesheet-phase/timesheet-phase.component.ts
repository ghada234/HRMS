import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Timesheetphase } from 'src/app/models/TimeSheetPhase';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { ConfirmationDialougeComponent } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge/confirmation-dialouge.component';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseService } from '../timesheet-phase.service';

@Component({
  selector: 'app-timesheet-phase',
  templateUrl: './timesheet-phase.component.html',
  styleUrls: ['./timesheet-phase.component.css']
})
export class TimesheetPhaseComponent implements OnInit {
  timesheetList:Timesheetphase[]=[]
  constructor(private timephaseservice:TimesheetPhaseService,private router:Router,private confirmation:ConfirmationDialougeService,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService
    ) { 
    this.timesheetList=this.timephaseservice.getTimeSheet_PhaseList();
  }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.gettimesheetList()
  }

  gettimesheetList(){
    return this.timephaseservice.getimesheetList().subscribe(res=>{
      if(res){
        this.timephaseservice.setTimeSheet_PhaseList(res);
        this.timesheetList=this.timephaseservice.getTimeSheet_PhaseList();

      }
    },error=>{
      console.log(error)
    })
  }


  
  openConfirmationDialog(id: number) {
    this.confirmation
      .confirm('Confirm please' ,'Do you want to delete timesheet Phase')
      .then((confirmed) => {
        this.timephaseservice.deletetimephase(id).subscribe(
          (res) => {
  
            this.toastr.success("timesheet phase deleted suceesfuly")
            console.log(res);
        
            // this.employees = this.employees.filter((x) => x.i !== productid);
          
          },
          (error) => {
            this.toastr.error("Can not delete timesheet phase")
          }
        );
      })
      .catch(() =>
        console.log(
          'User dismissed the dialog (e.g., by using ESC, clicking the cross icon, or clicking outside the dialog)'
        )
      );
  }
  
  


}
