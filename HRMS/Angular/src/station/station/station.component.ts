import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Station } from 'src/app/models/Station';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { SecurityService } from 'src/security/security.service';
import { StationService } from '../station.service';

@Component({
  selector: 'app-station',
  templateUrl: './station.component.html',
  styleUrls: ['./station.component.css']
})
export class StationComponent implements OnInit {
  stationList:Station[]=[]

  constructor(private stationservice:StationService,private confirmation:ConfirmationDialougeService,private toastr:ToastrService
   , private securityservice:SecurityService,private translate:TranslateService
    ) { 
    this.stationList=this.stationservice.getstationList();
  }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getStationList()
  }

  getStationList(){
    return this.stationservice.getStationList().subscribe(res=>{
      if(res){
        this.stationservice.setStationList(res);
        this.stationList=this.stationservice.getstationList();

      }
    },error=>{
      console.log(error)
    })
  }
  

  openConfirmationDialog(id: number) {
    this.confirmation
      .confirm('Confirm please' ,'Do you want to delete project')
      .then((confirmed) => {
        this.stationservice.deletestation(id).subscribe(
          (res) => {
  
            this.toastr.success("station deleted suceesfuly")
            console.log(res);
        
            // this.employees = this.employees.filter((x) => x.i !== productid);
          
          },
          (error) => {
            this.toastr.error("Can not delete station")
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
