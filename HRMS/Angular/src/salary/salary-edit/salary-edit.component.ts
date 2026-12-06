import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { CurrencyType } from 'src/app/models/Enum/CurrenyType';
import { Salary } from 'src/app/models/Salary';
import { SecurityService } from 'src/security/security.service';
import { SalaryService } from '../salary.service';

@Component({
  selector: 'app-salary-edit',
  templateUrl: './salary-edit.component.html',
  styleUrls: ['./salary-edit.component.css']
})
export class SalaryEditComponent implements OnInit {

  editSalaryForm:FormGroup;
  salary:Salary;

  constructor(private formBuilder: FormBuilder,private securityservice:SecurityService,private translate:TranslateService,
    
    private salaryservice:SalaryService,private toastr:ToastrService,private route:ActivatedRoute) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateAddSalaryForm();
    this.getsalaryById();
  }
  get salaryDetails(): FormArray {
    return this.editSalaryForm.get('salaryDetails') as FormArray;
  }

  CreateAddSalaryForm(){
    this.editSalaryForm = this.formBuilder.group({
  
      currencyType: ["", Validators.required],
      taxDeductions: ["", Validators.required],
      annualGrossSalary: ["", Validators.required],
    // estimatedMonthlySalary: ["", Validators.required],
      salaryDetails: this.formBuilder.array([]) // Initialize an empty FormArray
    });
  
  }

  getsalaryById(){
    this.salaryservice.getSalaryByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      console.log(res)
this.salary=res;
this.initalizeSalaryuForm();

    })
  }

  initalizeSalaryuForm(){
    this.editSalaryForm.get('annualGrossSalary').reset(this.salary.annualGrossSalary);
    this.editSalaryForm.get('currencyType').reset(this.salary.currencyType);
    
    this.editSalaryForm.get('taxDeductions').reset(this.salary.taxDeductions);
    // this.editSalaryForm.get('estimatedMonthlySalary').reset(this.salary.estimatedMonthlySalary);


      // Clear existing FormArray values
  while (this.salaryDetails.length !== 0) {
    this.salaryDetails.removeAt(0);
  }

  // Initialize salaryDetails FormArray with the salary details
  // Initialize salaryDetails FormArray with the salary details
  this.salary.salaryDetails.forEach(salaryDetail => {
    this.salaryDetails.push(
      this.formBuilder.group({
        amount: [salaryDetail.amount, Validators.required],
        name: [salaryDetail.name, Validators.required]
      })
    );
  });


 
  }
  
  addSalaryDetail(): void {
    const salaryDetailGroup = this.formBuilder.group({
      name: ["", Validators.required],
      amount: ["", Validators.required],
    });

    this.salaryDetails.push(salaryDetailGroup);
  }

  removeSalaryDetail(index: number): void {
    this.salaryDetails.removeAt(index);
  }

  onSubmit(){

this.salaryservice.Editsalary(+this.route.snapshot.paramMap.get("id"),this.editSalaryForm.value).subscribe(res=>{
  if(res){
    this.toastr.success("updated success")
  }
},error=>{
  this.toastr.error("faild updating")
})
  }

  getCurrencyTypeValues(): CurrencyType[] {

   
    var exittypes=Object.values(CurrencyType).filter(value => typeof value === 'number') as CurrencyType[];
    
    return exittypes
        
       
      }

}
