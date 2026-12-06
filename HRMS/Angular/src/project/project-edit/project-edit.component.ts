import { Component, OnInit, SimpleChanges } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Subscription, switchMap } from 'rxjs';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Project } from 'src/app/models/Project';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { ProjectService } from '../project.service';

@Component({
  selector: 'app-project-edit',
  templateUrl: './project-edit.component.html',
  styleUrls: ['./project-edit.component.css']
})
export class ProjectEditComponent implements OnInit {

  private subscription: Subscription;

  constructor(private pservice:ProjectService,private route:ActivatedRoute,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService,private employeeservice:EmployeeService,
    private router:Router
    ) { 
      console.log("hello constructor")
   
    }

 

  ngOnInit(): void {
    this.subscription = this.route.params.pipe(
      switchMap(params => {
        this.CreateProjectForm();
        console.log("hello from param")
  
        const projectId = +params['id'];
        this.getProjectById(projectId);
        this.getEmployeeList();
        this.getEmployeesByProjectId();
  
        return [];
      })
    ).subscribe();
    
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        
        this.translate.use(res)
      }
    })
   
  }
  project:Project

  editprojectForm:FormGroup;
  emplList:EmployeeDetail[]

  CreateProjectForm(){

    this.editprojectForm= new FormGroup({
      name: new FormControl('', Validators.required),
      projectDescription: new FormControl('', Validators.required),
    
      startDate: new FormControl('', Validators.required),
      endDate: new FormControl('', Validators.required),
      contactPerson: new FormControl('', Validators.required),
      contactTele: new FormControl('', Validators.required),
      empIds:new FormControl("",Validators.required)


      

    });

  }

  getProjectById(id: number) {
  this.subscription=  this.pservice.getProjectByid(id).subscribe(res => {
      if (res) {
        this.project = res;
        console.log(res)
        this.InitalizeForm();
      }
    },error=>{
      console.log(error)
    })
}
getEmployeesByProjectId(){
this.pservice.getEmployeesProjetc(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
  if(res){
    console.log(res)
  }
},error=>{
  console.log(error)
})
}
getEmployeeList(){
  this.employeeservice.getEmployees().subscribe(res=>{
    if(res){
      this.emplList=res;


    }
  },error=>{
    console.log(error)
  })
}

InitalizeForm(){
  this.editprojectForm.get('name').reset(this.project.name);
  this.editprojectForm.get('projectDescription').reset(this.project.projectDescription);
  this.editprojectForm.get('startDate').reset(new Date (this.project.startDate));
  this.editprojectForm.get('endDate').reset(new Date (this.project.endDate));
  this.editprojectForm.get('contactPerson').reset(this.project.contactPerson);
  this.editprojectForm.get('contactTele').reset(this.project.contactTele);
  this.editprojectForm.get('empIds').reset(this.project.empIds);

}

onsubmit(){

 this.pservice.EditProject(+this.route.snapshot.paramMap.get("id"),this.editprojectForm.value).subscribe(res=>{
  if(res){
    console.log("updated project")
    console.log(res)
    var prolist=this.pservice.getprojectList();
    this.editprojectForm.value.id=+this.route.snapshot.paramMap.get("id")
    
        const index = prolist.findIndex(sta => sta.id === +this.route.snapshot.paramMap.get("id"));
        prolist[index]=res;
      
     this.pservice.setprojectList(prolist);
    //  this.router.navigateByUrl("layout/project")

    this.toastr.success("Updated Successfully")
  }
 },error=>{
  this.toastr.error("faild updating")
 })
  
}
resetComponent(){
  this.project=null
}

ngOnDestroy(): void {
  // Clean up subscriptions or reset component state
  // this.subscription.unsubscribe();
 
}


}

