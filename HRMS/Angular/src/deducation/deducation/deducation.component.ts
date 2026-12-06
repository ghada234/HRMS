import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Deducation } from 'src/app/models/Deducation';
import { SecurityService } from 'src/security/security.service';
import { DeducationService } from '../deducation.service';

@Component({
  selector: 'app-deducation',
  templateUrl: './deducation.component.html',
  styleUrls: ['./deducation.component.css']
})
export class DeducationComponent implements OnInit {

  deducationList:Deducation[]

  constructor(private deducationserrvice:DeducationService,private router:Router,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getdedList()

  }

  getdedList(){
    this.deducationserrvice.getdeducationList().subscribe(res=>{
      if(res){
this.deducationList=res
      }
    },error=>{
      console.log(error)
    })
  }
}
