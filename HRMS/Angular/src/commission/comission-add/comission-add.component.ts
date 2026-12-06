import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Commission } from 'src/app/models/Comission';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { ComissionService } from '../comission.service';

@Component({
  selector: 'app-comission-add',
  templateUrl: './comission-add.component.html',
  styleUrls: ['./comission-add.component.css']
})
export class ComissionAddComponent implements OnInit {
  dateCustomClasses: DatepickerDateCustomClasses[]=[];

  constructor(private comervice:ComissionService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
    ,private translate:TranslateService,private securityservice:SecurityService) { 

      this.dateCustomClasses = [
        { date: new Date(), classes: ['bg-warning'] },
  
      ];
    }
    public bsConfig: Partial<BsDatepickerConfig> = {
      containerClass: 'theme-dark-blue',
      showWeekNumbers: false,
      dateInputFormat: 'YYYY-MM-DD',

      
    
    };
    
    AddComForm: FormGroup;
    userId:number;
    employeeList:EmployeeDetail[];
    ComissionList:Commission[]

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
   
    this.createaddComForm()
    this.getEmployeeList()
  }




  createaddComForm() {


    this.AddComForm = new FormGroup({
      title: new FormControl('', Validators.required),
      employeeId: new FormControl(null, Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      amount :new FormControl("", Validators.required)
    });

   
  }

  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }
  onsubmit(){
    this.AddComForm.value.addedBy=this.userId;
  

    this.comervice.AddEmployeeComL(this.AddComForm.value).subscribe(res=>{
      if(res){
        this.ComissionList=res;
       
        this.toastr.success("Comission Added Successfully")
        this.router.navigateByUrl("layout/commission");

      }
    },error=>{
      this.toastr.error("Failing Add Commission")
    })
   
  
    
  }




}
