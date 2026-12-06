import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Station } from 'src/app/models/Station';
import { StationService } from 'src/station/station.service';

@Component({
  selector: 'app-station-detail',
  templateUrl: './station-detail.component.html',
  styleUrls: ['./station-detail.component.css']
})
export class StationDetailComponent implements OnInit {

  station:Station;
  constructor(private stationservice:StationService,private route:ActivatedRoute) { }

  ngOnInit(): void {
    this.getStationById(+this.route.snapshot.paramMap.get("id"));
  }
  getStationById(id){
    this.stationservice.getStationByid(id).subscribe(res=>{
      this.station=res;
      
    },error=>{
      console.log(error);
    })
  }

}
