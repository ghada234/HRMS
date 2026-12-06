import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Station } from 'src/app/models/Station';
import { SecurityService } from 'src/security/security.service';
import { StationService } from 'src/station/station.service';
import { DepartementService } from '../departement.service';

@Component({
  selector: 'app-departement-add',
  templateUrl: './departement-add.component.html',
  styleUrls: ['./departement-add.component.css']
})
export class DepartementAddComponent implements OnInit {
  AddDepartmnetForm:FormGroup;
  StationList:Station[]
  userId:number;
  constructor(private departmnetservice:DepartementService,private router:Router,private stationservice:StationService
    ,private toastr:ToastrService,private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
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


    this.CreateDepartmnetForm()
    this.getStationList()

  }

  CreateDepartmnetForm(){

    this.AddDepartmnetForm= new FormGroup({
      name: new FormControl('', Validators.required),
      information: new FormControl('', Validators.required),
      place: new FormControl('', Validators.required),
      stationsId: new FormControl('', Validators.required),


    });

    

  }

  get  stationControl() {
    return this.AddDepartmnetForm.get('stationsId');
  }

  getStationList(){
    this.stationservice.getStationList().subscribe(res=>{
      if(res){
        this.StationList=res
      }
    },error=>{
      console.log(error)
    })
  }

  onsubmit(){
    this.AddDepartmnetForm.value.addedBy=this.userId;
    this.departmnetservice.AddDepartmnet(this.AddDepartmnetForm.value).subscribe(res=>{
      if(res){

        var depList=this.departmnetservice.getdepartementList();
        depList.push(res);
        this.departmnetservice.setdepartementList(depList);
      
        this.toastr.success("department added sucessfuly")
        this.router.navigateByUrl("layout/department");

      }
    })

  }

}
