import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Departmnet } from 'src/app/models/Department';
import { SecurityService } from 'src/security/security.service';
import { DepartementService } from '../departement.service';

@Component({
  selector: 'app-departement',
  templateUrl: './departement.component.html',
  styleUrls: ['./departement.component.css']
})
export class DepartementComponent implements OnInit {
  departmentList:Departmnet[]
  constructor(private departmnetservice:DepartementService,private toastr:ToastrService,private securityservice:SecurityService,private translate:TranslateService) {

    this.departmentList=this.departmnetservice.getdepartementList()
   }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    
    this.getDepartmnetList();
  }
  getDepartmnetList(){
  this.departmnetservice.getDepartmentList().subscribe(res=>{
    if(res){



 
   this.departmnetservice.setdepartementList(res);
   var deplist=this.departmnetservice.getdepartementList();
this.departmentList=deplist;
  

   console.log(res)
    }
  },error=>{
    console.log(error)
  })

  }

}
