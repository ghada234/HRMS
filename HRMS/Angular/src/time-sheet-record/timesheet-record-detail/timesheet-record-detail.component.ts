import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { TimeSheetRecord } from 'src/app/models/TimeSheetRecord';
import { SecurityService } from 'src/security/security.service';
import { TimesheetRecordService } from '../timesheet-record.service';

@Component({
  selector: 'app-timesheet-record-detail',
  templateUrl: './timesheet-record-detail.component.html',
  styleUrls: ['./timesheet-record-detail.component.css']
})
export class TimesheetRecordDetailComponent implements OnInit {

  timesheet:TimeSheetRecord
  constructor(private timesheetservice:TimesheetRecordService,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getimesheetbyId(+this.route.snapshot.paramMap.get("id"));
  }

 getimesheetbyId(id: number) {
    this.timesheetservice.gettimesheetid(id).subscribe(res => {
      if (res) {
        this.timesheet = res;
      }
    },error=>{
      console.log(error)
    })

  }


}
