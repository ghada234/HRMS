import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Timesheetphase } from 'src/app/models/TimeSheetPhase';
import { SecurityService } from 'src/security/security.service';
import { TimesheetPhaseService } from '../timesheet-phase.service';

@Component({
  selector: 'app-timesheet-phase-detail',
  templateUrl: './timesheet-phase-detail.component.html',
  styleUrls: ['./timesheet-phase-detail.component.css']
})
export class TimesheetPhaseDetailComponent implements OnInit {

  timesheet:Timesheetphase
  constructor(private timesheetservice:TimesheetPhaseService,private route:ActivatedRoute,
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
