import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Bonus } from 'src/app/models/Bonus';
import { SecurityService } from 'src/security/security.service';
import { BonusService } from '../bonus.service';

@Component({
  selector: 'app-bonus',
  templateUrl: './bonus.component.html',
  styleUrls: ['./bonus.component.css']
})
export class BonusComponent implements OnInit {
  BonusList:Bonus[]

  constructor(private Bonusserrvice:BonusService,private router:Router,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getbonusList()

  }

  getbonusList(){
    this.Bonusserrvice.getBonusList().subscribe(res=>{
      if(res){
this.BonusList=res
      }
    },error=>{
      console.log(error)
    })
  }

}
