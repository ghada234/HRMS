import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { JobTitle } from 'src/app/models/JobTitle';
import { SecurityService } from 'src/security/security.service';
import { JobTitleService } from '../job-title.service';

@Component({
  selector: 'app-job-title-detail',
  templateUrl: './job-title-detail.component.html',
  styleUrls: ['./job-title-detail.component.css']
})
export class JobTitleDetailComponent implements OnInit {

  jobtitle:JobTitle;
  constructor(private jobtitleservice:JobTitleService,private route:ActivatedRoute, private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
  this.getjobTitleById()
  }

getjobTitleById(){
  this.jobtitleservice.GetMenuById(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
      console.log(res)
      this.jobtitle=res;
    }
  },error=>{
    console.log(error)
  })
}

}
