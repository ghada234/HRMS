import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { Loan } from 'src/app/models/Loan';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { LoanService } from '../loan.service';

@Component({
  selector: 'app-loan-edit',
  templateUrl: './loan-edit.component.html',
  styleUrls: ['./loan-edit.component.css']
})
export class LoanEditComponent implements OnInit {
  EditLoanForm: FormGroup;
  userId:number;
  employeeList:EmployeeDetail[];
  Loan:Loan

  constructor(private loanservice:LoanService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
    ,private securityservice:SecurityService,private translate:TranslateService,private route:ActivatedRoute) { }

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
    this.createEditLoanForm();
    this.getLaonById();
    this.getEmployeeList();
   
   
  }
  createEditLoanForm() {


    this.EditLoanForm = new FormGroup({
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
  getLaonById(){
    this.loanservice.getloanByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
 
     if(res){
       this.Loan=res;
       this.InitilizeForm();
       
     }
    },error=>{
     console.log(error)
    })
 
   }


   InitilizeForm(){
    this.EditLoanForm.get('title').reset(this.Loan?.title);
    this.EditLoanForm.get('employeeId').reset(this.Loan?.employeeId);
    this.EditLoanForm.get('describtion').reset(this.Loan?.describtion);
    this.EditLoanForm.get('date').reset(new Date (this.Loan?.date));
    this.EditLoanForm.get('amount').reset(this.Loan?.amount);

  }

  onsubmit(){
    this.loanservice.EditEmployeeLoan(+this.route.snapshot.paramMap.get("id"),this.EditLoanForm.value).subscribe(res=>{
      if(res){
     this.toastr.success("Loan Updated Successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })

  }


}
