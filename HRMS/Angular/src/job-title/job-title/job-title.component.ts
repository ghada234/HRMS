import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { JobTitle } from 'src/app/models/JobTitle';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { SecurityService } from 'src/security/security.service';
import { JobTitleService } from '../job-title.service';

@Component({
  selector: 'app-job-title',
  templateUrl: './job-title.component.html',
  styleUrls: ['./job-title.component.css']
})
export class JobTitleComponent implements OnInit {

  jobTitle:JobTitle[]=[];

  constructor(private jobtitleservice:JobTitleService,private confirmationbox:ConfirmationDialougeService,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService
    ) {
    this.jobTitle=this.jobtitleservice.getJobTitleList();

   }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getJobTitleList()
  }
  getJobTitleList(){
    this.jobtitleservice.getMenuItem().subscribe(res=>{
      if(res){
         console.log(res)
        //  this.jobTitle=res;

         this.jobtitleservice.setJobTitleList(res);
        this.jobTitle=this.jobtitleservice.getJobTitleList();
      }
    },error=>{
      console.log(error);
    })
    
  }

  openConfirmationDialog(id: number) {
    this.confirmationbox
      .confirm('Confirm please' ,'Do you want to delete jobtitle')
      .then((confirmed) => {
        this.jobtitleservice.deleteJobTitle(id).subscribe(
          (res) => {

            this.toastr.success("jobtitle deleted suceesfuly")
            console.log(res);
        
            // this.employees = this.employees.filter((x) => x.i !== productid);
          
          },
          (error) => {
            this.toastr.error("Can not delete jobtitle")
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
