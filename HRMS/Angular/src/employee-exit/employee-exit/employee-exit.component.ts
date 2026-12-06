import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeExit } from 'src/app/models/EmployeeExit';
import { SecurityService } from 'src/security/security.service';
import { EmployeeExitService } from '../employee-exit.service';

@Component({
  selector: 'app-employee-exit',
  templateUrl: './employee-exit.component.html',
  styleUrls: ['./employee-exit.component.css']
})
export class EmployeeExitComponent implements OnInit {
  empExitList:EmployeeExit[]=[];

  constructor(private employeexitservice:EmployeeExitService,private router:Router,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { 

    this.empExitList=this.employeexitservice.getemplyeeexitlis();
  }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
   
    this.getEmloeeexitlist()

  }

  getEmloeeexitlist(){
    this.employeexitservice.getEmployeeExitList().subscribe(res=>{
      if(res){
        console.log(res);
        this.employeexitservice.setemplyeeexitlist(res);
        this.empExitList=this.employeexitservice.getemplyeeexitlis();

      }
    },error=>{
      console.log(error)
    });
  }

}
