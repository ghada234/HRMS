import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Station } from 'src/app/models/Station';
import { SecurityService } from 'src/security/security.service';
import { StationService } from '../station.service';

@Component({
  selector: 'app-stations-detail',
  templateUrl: './stations-detail.component.html',
  styleUrls: ['./stations-detail.component.css']
})
export class StationsDetailComponent implements OnInit {
  station: Station
  constructor(private staionservice: StationService,private route:ActivatedRoute,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getStationById(+this.route.snapshot.paramMap.get("id"));
  }
  getStationById(id: number) {
    this.staionservice.getStationByid(id).subscribe(res => {
      if (res) {
        this.station = res;
      }
    },error=>{
      console.log(error)
    })

  }

}
