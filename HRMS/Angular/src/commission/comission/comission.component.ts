import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Commission } from 'src/app/models/Comission';
import { LoanService } from 'src/loan/loan.service';
import { SecurityService } from 'src/security/security.service';
import { ComissionService } from '../comission.service';

@Component({
  selector: 'app-comission',
  templateUrl: './comission.component.html',
  styleUrls: ['./comission.component.css']
})
export class ComissionComponent implements OnInit {
  comList:Commission[]

  constructor(private comervice:ComissionService,private router:Router,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getComList()

  }

  getComList(){
    this.comervice.getComList().subscribe(res=>{
      if(res){
this.comList=res
      }
    },error=>{
      console.log(error)
    })
  }

}
