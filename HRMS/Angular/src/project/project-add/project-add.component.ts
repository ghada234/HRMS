import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Project } from 'src/app/models/Project';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { ProjectService } from '../project.service';

@Component({
  selector: 'app-project-add',
  templateUrl: './project-add.component.html',
  styleUrls: ['./project-add.component.css']
})
export class ProjectAddComponent implements OnInit {
  AddProjectForm:FormGroup;
  projectList:Project[]=[]
  userId:number;
  employeeList:EmployeeDetail[]
  constructor(private projectservice:ProjectService,private router:Router,private securityservice:SecurityService,private translate:TranslateService
    ,private employeesevice:EmployeeService
    ) {


   }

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
    this.CreateProjectForm();
    this.getEmployeeList()

  }

  CreateProjectForm(){

    this.AddProjectForm= new FormGroup({
      name: new FormControl('', Validators.required),
      projectDescription: new FormControl('', Validators.required),
    
      startDate: new FormControl('', Validators.required),
      endDate: new FormControl('', Validators.required),
      contactPerson: new FormControl('', Validators.required),
      contactTele: new FormControl('', Validators.required),
      empIds: new FormControl('', Validators.required),

      

    });

  }
  get employeeControl() {
    return this.AddProjectForm.get('empIds');
  }

  getEmployeeList(){
    this. employeesevice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }


  onsubmit(){
    this.AddProjectForm.value.addedBy=this.userId;
    this.projectservice.AddProject(this.AddProjectForm.value).subscribe(res=>{
      if(res){
        var projectlist=this.projectservice.getprojectList();
       this.projectList.push(res);
        this.projectservice.setprojectList(projectlist)
        this.router.navigateByUrl("layout/project");


      }
    })



  }

}
