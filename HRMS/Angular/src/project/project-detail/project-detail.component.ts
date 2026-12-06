import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Project } from 'src/app/models/Project';
import { SecurityService } from 'src/security/security.service';
import { ProjectService } from '../project.service';

@Component({
  selector: 'app-project-detail',
  templateUrl: './project-detail.component.html',
  styleUrls: ['./project-detail.component.css']
})
export class ProjectDetailComponent implements OnInit {

  project:Project;
  empList:EmployeeDetail[]
  constructor(private pservice:ProjectService,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }


  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getProjectById(+this.route.snapshot.paramMap.get("id"));

    this.getEmployeesOfProject()

  }
  getProjectById(id: number) {
    this.pservice.getProjectByid(id).subscribe(res => {
      if (res) {
        this.project = res;
        console.log(res)
      }
    },error=>{
      console.log(error)
    })

  
}

getEmployeesOfProject(){
  this.pservice.getEmployeesProjetc(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
    if(res){
      this.empList=res
    }
  })
}
}
