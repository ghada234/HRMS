import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeBadge } from 'src/app/models/EmployeeBadge';
import { SecurityService } from 'src/security/security.service';
import { EmployeebadgeService } from '../employeebadge.service';

@Component({
  selector: 'app-employeebadgeedetail',
  templateUrl: './employeebadgeedetail.component.html',
  styleUrls: ['./employeebadgeedetail.component.css']
})
export class EmployeebadgeedetailComponent implements OnInit {

  employeebadge:EmployeeBadge;
  constructor(private translate:TranslateService,private securityservice:SecurityService,private badge:EmployeebadgeService,private  route:ActivatedRoute) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    }
    )
    this.getBadgeById();
  }


  getBadgeById(){
    this.badge.getBadgebyid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.employeebadge=res;
      }
    },error=>{
      console.log(error)
    })
  }
}
