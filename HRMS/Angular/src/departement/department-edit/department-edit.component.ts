import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Departmnet } from 'src/app/models/Department';
import { Station } from 'src/app/models/Station';
import { SecurityService } from 'src/security/security.service';
import { StationService } from 'src/station/station.service';
import { DepartementService } from '../departement.service';

@Component({
  selector: 'app-department-edit',
  templateUrl: './department-edit.component.html',
  styleUrls: ['./department-edit.component.css']
})
export class DepartmentEditComponent implements OnInit {

  constructor(private departmentservice:DepartementService,private route:ActivatedRoute,private stationservice:StationService,

    private router:Router,private securityservice:SecurityService,private translate:TranslateService,private toastr:ToastrService
    ) { }
  EditDepartmentForm:FormGroup;
  departmnet:Departmnet
  stationList:Station[];
  

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })

    this.CreateDepartmnetEditForm();

    this.getDepartmentById(+this.route.snapshot.paramMap.get("id"));

    this.getStationList()
  }

  CreateDepartmnetEditForm(){

    this.EditDepartmentForm= new FormGroup({
      name: new FormControl('', Validators.required),
      information: new FormControl('', Validators.required),
      place: new FormControl('', Validators.required),
      stationsId: new FormControl('', Validators.required),


    });



  }

  initalizeDepartmentEditForm(){
    this.EditDepartmentForm.get('name').reset(this.departmnet.name);
    this.EditDepartmentForm.get('information').reset(this.departmnet.information);
    this.EditDepartmentForm.get("place").reset(this.departmnet.place);
    this.EditDepartmentForm.get('stationsId').reset(this.departmnet.stationsId);
      
  }
  getDepartmentById(id:number){
    this.departmentservice.getDepartmentByid(id).subscribe(res=>{
    this.departmnet=res
    this.initalizeDepartmentEditForm();
    })
  }


  getStationList(){
    this.stationservice.getStationList().subscribe(res=>{
      if(res){
        this.stationList=res;
      
      }
    },error=>{
      console.log(error)
    })
  }

  onsubmit(){
    this.departmentservice.UpdateDepartmnet(+this.route.snapshot.paramMap.get("id"),this.EditDepartmentForm.value)
    .subscribe(res=>{
      if(res){

        var deplist=this.departmentservice.getdepartementList();
    
        const index = deplist.findIndex(dep => dep.id === +this.route.snapshot.paramMap.get("id"));
        deplist[index]=res;
      
     this.departmentservice.setdepartementList(deplist);
     this.toastr.success("Updated Successfully")
    
        // this.router.navigateByUrl("layout/department")
      }
    })

  }

}
