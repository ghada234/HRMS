import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Bonus } from 'src/app/models/Bonus';
import { SecurityService } from 'src/security/security.service';
import { BonusService } from '../bonus.service';

@Component({
  selector: 'app-bonus-detail',
  templateUrl: './bonus-detail.component.html',
  styleUrls: ['./bonus-detail.component.css']
})
export class BonusDetailComponent implements OnInit {

  bonus:Bonus;

  constructor(private bonusservice:BonusService,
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
  this.bonusservice.getBonusByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
this.bonus=res
    }
  })
}

}
