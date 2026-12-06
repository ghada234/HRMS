import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Permssion } from 'src/app/models/Permission';
import { SecurityService } from 'src/security/security.service';
import { PermissionService } from '../permission.service';

@Component({
  selector: 'app-permission-detail',
  templateUrl: './permission-detail.component.html',
  styleUrls: ['./permission-detail.component.css']
})
export class PermissionDetailComponent implements OnInit {

  permission:Permssion;

  constructor(private permissionservice:PermissionService, private route:ActivatedRoute,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getPermissionById()
  }

  getPermissionById(){
    this.permissionservice.getPermissionById(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.permission=res;
      }
    },error=>{
      console.log(error);
    })
  }

}
