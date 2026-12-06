import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Departmnet } from 'src/app/models/Department';
import { SecurityService } from 'src/security/security.service';
import { DepartementService } from '../departement.service';

@Component({
  selector: 'app-departement-detail',
  templateUrl: './departement-detail.component.html',
  styleUrls: ['./departement-detail.component.css']
})
export class DepartementDetailComponent implements OnInit {
  departmnet:Departmnet;

  constructor(private departementservice:DepartementService,private route:ActivatedRoute
    ,  private securityservice:SecurityService,private translate:TranslateService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getStationById(+this.route.snapshot.paramMap.get("id"));
  }


  getStationById(id: number) {
    this.departementservice.getDepartmentByid(id).subscribe(res => {
      if (res) {
        this.departmnet = res;
      }
    },error=>{
      console.log(error)
    })

  }
}
