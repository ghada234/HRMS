import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Project } from 'src/app/models/Project';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { SecurityService } from 'src/security/security.service';
import { ProjectService } from '../project.service';

@Component({
  selector: 'app-project',
  templateUrl: './project.component.html',
  styleUrls: ['./project.component.css']
})
export class ProjectComponent implements OnInit {

  projectList:Project[]
  constructor(private projectservice:ProjectService,private router:Router,private confirmation:ConfirmationDialougeService,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ) { 

    this.projectList=this.projectservice.getprojectList();
  }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getProjectList()
  }

  getProjectList(){
    return this.projectservice.getProjectList().subscribe(res=>{
      if(res){
        this.projectservice.setprojectList(res);
        this.projectList=this.projectservice.getprojectList();
      }
    },error=>{
      console.log(error)
    })
  }



  openConfirmationDialog(id: number) {
    this.confirmation
      .confirm('Confirm please' ,'Do you want to delete project')
      .then((confirmed) => {
        this.projectservice.deleteproject(id).subscribe(
          (res) => {
  
            this.toastr.success("project deleted suceesfuly")
            console.log(res);
        
            // this.employees = this.employees.filter((x) => x.i !== productid);
          
          },
          (error) => {
            this.toastr.error("Can not delete project")
          }
        );
      })
      .catch(() =>
        console.log(
          'User dismissed the dialog (e.g., by using ESC, clicking the cross icon, or clicking outside the dialog)'
        )
      );
  }
  



  
}
