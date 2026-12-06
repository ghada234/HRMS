import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Deducation } from 'src/app/models/Deducation';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { DeducationService } from '../deducation.service';

@Component({
  selector: 'app-deducation-add',
  templateUrl: './deducation-add.component.html',
  styleUrls: ['./deducation-add.component.css']
})
export class DeducationAddComponent implements OnInit {

  dateCustomClasses: DatepickerDateCustomClasses[]=[];

  constructor(private deducationsrvice:DeducationService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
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
    
    AdddedForm: FormGroup;
    userId:number;
    employeeList:EmployeeDetail[];
    deducationList:Deducation[]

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


    this.AdddedForm= new FormGroup({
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
    this.AdddedForm.value.addedBy=this.userId;
  

    this.deducationsrvice.AddEmployeededucationL(this.AdddedForm.value).subscribe(res=>{
      if(res){
        this.deducationList=res;
       
        this.toastr.success("deducation Added Successfully")
        this.router.navigateByUrl("layout/deducation");

      }
    },error=>{
      this.toastr.error("Failing Add Deducation")
    })
   
  
    
  }

}
