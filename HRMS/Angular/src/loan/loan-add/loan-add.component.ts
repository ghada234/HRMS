import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Loan } from 'src/app/models/Loan';
import { EmployeeExitService } from 'src/employee-exit/employee-exit.service';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { LoanService } from '../loan.service';

@Component({
  selector: 'app-loan-add',
  templateUrl: './loan-add.component.html',
  styleUrls: ['./loan-add.component.css']
})
export class LoanAddComponent implements OnInit {
  dateCustomClasses: DatepickerDateCustomClasses[]=[];

  constructor(private laonservice:LoanService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
    ,private securityservice:SecurityService,private translate:TranslateService) { 
      
      this.dateCustomClasses = [
        { date: new Date(), classes: ['bg-warning'] },
  
      ];
    }
    public bsConfig: Partial<BsDatepickerConfig> = {
      containerClass: 'theme-dark-blue',
      showWeekNumbers: false,
      dateInputFormat: 'YYYY-MM-DD',

      
    
    };

    AddLoanForm: FormGroup;
    userId:number;
    employeeList:EmployeeDetail[];
    LoanList:Loan[]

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
   
    this.createaddLoanForm()
    this.getEmployeeList()
  }


  createaddLoanForm() {


    this.AddLoanForm = new FormGroup({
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
    this.AddLoanForm.value.addedBy=this.userId;
  

    this.laonservice.AddEmployeeloan(this.AddLoanForm.value).subscribe(res=>{
      if(res){
        this.LoanList=res;
       
        this.toastr.success("Loan Added Successfully")
        this.router.navigateByUrl("layout/loan");

      }
    },error=>{
      this.toastr.error("Failing Add Loan")
    })
   
  
    
  }


}
