import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Commission } from 'src/app/models/Comission';
import { SecurityService } from 'src/security/security.service';
import { ComissionService } from '../comission.service';

@Component({
  selector: 'app-comission-detail',
  templateUrl: './comission-detail.component.html',
  styleUrls: ['./comission-detail.component.css']
})
export class ComissionDetailComponent implements OnInit {
  comm:Commission;

  constructor(private comservice:ComissionService,
    private securityservice:SecurityService,private translate:TranslateService,private route:ActivatedRoute) { }


  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
        
      }
    })
    this.getcommById();

}

getcommById()
{
  this.comservice.getComByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
this.comm=res
    }
  })
}
}
