import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Station } from 'src/app/models/Station';
import { SecurityService } from 'src/security/security.service';
import { StationService } from '../station.service';

@Component({
  selector: 'app-stations-edit',
  templateUrl: './stations-edit.component.html',
  styleUrls: ['./stations-edit.component.css']
})
export class StationsEditComponent implements OnInit {
  EditStationForm:FormGroup;
  station:Station;
  constructor(private stationservice:StationService,private route:ActivatedRoute,private securityservice:SecurityService,private translate:TranslateService
    ,private toastr:ToastrService,private router:Router
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateStationForm();
    this.getStationById(+this.route.snapshot.paramMap.get("id"));
  }
  CreateStationForm(){

    this.EditStationForm= new FormGroup({
      name: new FormControl('', Validators.required),
      information: new FormControl('', Validators.required),
      place: new FormControl('', Validators.required),

    });

  }

  getStationById(id: number) {
    this.stationservice.getStationByid(id).subscribe(res => {
      if (res) {
        this.station = res;
        this.initalizeMenuForm()
       
      }
    },error=>{
      console.log(error)
    })

  }

  initalizeMenuForm(){
    this.EditStationForm.get('name').reset(this.station.name);
    this.EditStationForm.get('information').reset(this.station.information);
 
    this.EditStationForm.get('place').reset(this.station.place);
 
  }
  onsubmit(){
    this.stationservice.Editstation(+this.route.snapshot.paramMap.get("id"),this.EditStationForm.value)
    .subscribe(res=>{
      if(res){
        var sationList=this.stationservice.getstationList();
    
        const index = sationList.findIndex(sta => sta.id === +this.route.snapshot.paramMap.get("id"));
        sationList[index]=res;
      
     this.stationservice.setStationList(sationList);
     this.toastr.success("Updated Successfully")
    //  this.router.navigateByUrl("layout/station");
      
      }
    },error=>{
      console.log(error)
    })

  }
}
