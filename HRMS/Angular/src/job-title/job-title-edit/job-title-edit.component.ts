import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { JobTitle } from 'src/app/models/JobTitle';
import { SecurityService } from 'src/security/security.service';
import { JobTitleService } from '../job-title.service';

@Component({
  selector: 'app-job-title-edit',
  templateUrl: './job-title-edit.component.html',
  styleUrls: ['./job-title-edit.component.css']
})
export class JobTitleEditComponent implements OnInit {
  jobEditForm:FormGroup;
  jobTitle:JobTitle;
  constructor(private jobservice:JobTitleService, private router:Router,private route:ActivatedRoute,
    private securityservice:SecurityService,private translate:TranslateService,private toastr:ToastrService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreatejobForm();
    this.getjobTitleById()
  }
  CreatejobForm(){

    this.jobEditForm= new FormGroup({
      name: new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
     


    });

  }

  getjobTitleById(){
    this.jobservice.GetMenuById(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.jobTitle=res;
        this.initalizeForm()

      }
    },error=>{
      console.log(error)
    })
  }

  initalizeForm(){

    this.jobEditForm.get('name').reset(this.jobTitle.name);
    this.jobEditForm.get('describtion').reset(this.jobTitle.describtion);

  }

  onsubmit(){

    this.jobservice.EditJobTitle(+this.route.snapshot.paramMap.get("id"),this.jobEditForm.value).subscribe(res=>{

      if(res){
        var jobTitleList=this.jobservice.getJobTitleList();
        const updatedjobtitle = jobTitleList.find(job => job.id === +this.route.snapshot.paramMap.get("id"));
        const index = jobTitleList.findIndex(job => job.id === +this.route.snapshot.paramMap.get("id"));
        jobTitleList[index]=res;
      
     this.jobservice.setJobTitleList(jobTitleList);
        this.toastr.success("updated succesfully");
        // this.router.navigateByUrl("layout/jobtitle");
        
      }
    },error=>{
      console.log(error)
    })

  }


  

}
