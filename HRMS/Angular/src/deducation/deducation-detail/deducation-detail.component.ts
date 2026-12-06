import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Deducation } from 'src/app/models/Deducation';
import { SecurityService } from 'src/security/security.service';
import { DeducationService } from '../deducation.service';

@Component({
  selector: 'app-deducation-detail',
  templateUrl: './deducation-detail.component.html',
  styleUrls: ['./deducation-detail.component.css']
})
export class DeducationDetailComponent implements OnInit {

  deducation:Deducation;

  constructor(private deducationservice:DeducationService,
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
  this.deducationservice.getdeducationByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
this.deducation=res
    }
  })
}

}
