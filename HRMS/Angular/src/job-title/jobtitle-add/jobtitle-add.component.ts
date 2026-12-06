import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { SecurityService } from 'src/security/security.service';
import { JobTitleService } from '../job-title.service';

@Component({
  selector: 'app-jobtitle-add',
  templateUrl: './jobtitle-add.component.html',
  styleUrls: ['./jobtitle-add.component.css']
})
export class JobtitleAddComponent implements OnInit {
jobAddForm:FormGroup;
userId:number;
  constructor(private jobservice:JobTitleService, private router:Router,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService
    
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.securityservice.curentUser$.subscribe(res=>{
      if(res){
        this.userId=res.Id;
      }
    })
    this.CreatejobForm();
  }

  CreatejobForm(){

    this.jobAddForm= new FormGroup({
      name: new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
     


    });

  }

  onsubmit(){
    this.jobAddForm.value.addedBy=this.userId;
    this.jobservice.AddJobTitle(this.jobAddForm.value).subscribe(res=>{
      if(res){
         var  jobList=this.jobservice.getJobTitleList();
         jobList.push(res);
       this.jobservice.setJobTitleList(jobList)
         this.toastr.success("JobTitle Added Successfuly")

       this.router.navigateByUrl("layout/jobtitle");


      }
    })


  }
}
