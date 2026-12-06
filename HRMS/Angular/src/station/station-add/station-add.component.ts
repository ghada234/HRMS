import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { SecurityService } from 'src/security/security.service';
import { StationService } from '../station.service';

@Component({
  selector: 'app-station-add',
  templateUrl: './station-add.component.html',
  styleUrls: ['./station-add.component.css']
})
export class StationAddComponent implements OnInit {
  AddStationForm:FormGroup;
  userId:number;
  
  constructor(private stationservice:StationService,private router:Router,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.CreateStationForm();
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
    
  }
  CreateStationForm(){

    this.AddStationForm= new FormGroup({
      name: new FormControl('', Validators.required),
      information: new FormControl('', Validators.required),
      place: new FormControl('', Validators.required),

    });

  }


  
  onsubmit(){
    this.AddStationForm.value.addedBy=this.userId;
    this.stationservice.AddStation(this.AddStationForm.value).subscribe(res=>{
      if(res){
        var stationList=this.stationservice.getstationList();
        stationList.push(res);
        this.stationservice.setStationList(stationList)
        this.router.navigateByUrl("layout/station");


      }
    })

  }

}
