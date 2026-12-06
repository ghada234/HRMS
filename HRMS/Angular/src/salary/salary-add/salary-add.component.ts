import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { CurrencyType } from 'src/app/models/Enum/CurrenyType';
import { SecurityService } from 'src/security/security.service';
import { SalaryService } from '../salary.service';

@Component({
  selector: 'app-salary-add',
  templateUrl: './salary-add.component.html',
  styleUrls: ['./salary-add.component.css']
})
export class SalaryAddComponent implements OnInit {
 addSalaryForm:FormGroup;

 
  constructor(private formBuilder: FormBuilder,private securityservice:SecurityService,private translate:TranslateService,
    
    private salaryservice:SalaryService,private toastr:ToastrService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.CreateAddSalaryForm();
  }
  get salaryDetails(): FormArray {
    return this.addSalaryForm.get('salaryDetails') as FormArray;
  }

  CreateAddSalaryForm(){
    this.addSalaryForm = this.formBuilder.group({
  
      currencyType: ["", Validators.required],
      taxDeductions: ["", Validators.required],
      annualGrossSalary: ["", Validators.required],
   
      salaryDetails: this.formBuilder.array([]) // Initialize an empty FormArray
    });
  
  }
  getCurrencyTypeValues(): CurrencyType[] {

   
    var exittypes=Object.values(CurrencyType).filter(value => typeof value === 'number') as CurrencyType[];
    
    return exittypes
        
       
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
        console.log(this.addSalaryForm.value);
        this.salaryservice.AddSalary(this.addSalaryForm.value).subscribe(res=>{
          if(res){
this.toastr.success("salard added success")
          }
        },error=>{
          this.toastr.error("salary add faild")
        })

      }

}
