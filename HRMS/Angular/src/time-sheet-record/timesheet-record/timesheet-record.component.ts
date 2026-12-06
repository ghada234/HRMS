import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { TimeSheetRecord } from 'src/app/models/TimeSheetRecord';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { SecurityService } from 'src/security/security.service';
import { TimesheetRecordService } from '../timesheet-record.service';

@Component({
  selector: 'app-timesheet-record',
  templateUrl: './timesheet-record.component.html',
  styleUrls: ['./timesheet-record.component.css']
})
export class TimesheetRecordComponent implements OnInit {
  timesheetList:TimeSheetRecord[]=[]
  constructor(private timesheetservice:TimesheetRecordService,private router:Router,private confirmation:ConfirmationDialougeService,private toastr:ToastrService
   , private securityservice:SecurityService,private translate:TranslateService
    ) { 

    this.timesheetList=this.timesheetservice.getTimeSheet_recordList();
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
    return this.timesheetservice.getimesheetList().subscribe(res=>{
      if(res){
        console.log(res)
        this.timesheetservice.setTimeSheet_recordList(res);
        this.timesheetList=this.timesheetservice.getTimeSheet_recordList();

      }
    },error=>{
      console.log(error)
    })
  }


  openConfirmationDialog(id: number) {
    this.confirmation
      .confirm('Confirm please' ,'Do you want to delete timesheet record')
      .then((confirmed) => {
        this.timesheetservice.deletetimerecord(id).subscribe(
          (res) => {
  
            this.toastr.success("timesheet record deleted suceesfuly")
            console.log(res);
        
            // this.employees = this.employees.filter((x) => x.i !== productid);
          
          },
          (error) => {
            this.toastr.error("Can not delete timesheet record")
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
