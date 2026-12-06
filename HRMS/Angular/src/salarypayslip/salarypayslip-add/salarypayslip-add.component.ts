import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { HrModule } from 'src/app/models/Enum/HrModule';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { SalarypayslipService } from '../salarypayslip.service';

@Component({
  selector: 'app-salarypayslip-add',
  templateUrl: './salarypayslip-add.component.html',
  styleUrls: ['./salarypayslip-add.component.css']
})
export class SalarypayslipAddComponent implements OnInit {
  addSalaryForm:FormGroup;
  userId:number;
  public bsConfig: Partial<BsDatepickerConfig> = {
    containerClass: 'theme-dark-blue',
    showWeekNumbers: false,
    dateInputFormat: 'YYYY-MM-DD',

    
  
  };
  dateCustomClasses: { date: Date; classes: string[]; }[];

  constructor(private formBuilder: FormBuilder,private securityservice:SecurityService,private translate:TranslateService,
    
    private salarypayslipservice:SalarypayslipService,private toastr:ToastrService,private employeeservice:EmployeeService) { 
      this.dateCustomClasses = [
        { date: new Date(), classes: ['bg-warning'] },
  
      ];
    }
employeeList:EmployeeDetail[]
  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res);
      }
    })
    this.securityservice.curentUser$.subscribe(res=>{
      if(res){
        this.userId=res.Id;
      }
    })
    this.CreateAddSalaryForm()
    this.getEmployeeList();
  }


  get salaryItems(): FormArray {
    return this.addSalaryForm.get('salaryItems') as FormArray;
  }
  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }

  CreateAddSalaryForm(){
    this.addSalaryForm = this.formBuilder.group({
  
      employeeId: ["", Validators.required],
      startDate: ["", Validators.required],
      endDate: ["", Validators.required],
   
      salaryItems: this.formBuilder.array([])// Initialize an empty FormArray
    });
  
  }

  addSalaryItem(): void {
    const salaryItemGroup = this.formBuilder.group({
      name: ["", Validators.required],
      amount: ["", Validators.required],
     hRModule:["",Validators.required]
    });

    this.salaryItems.push(salaryItemGroup);
  }

  removeSalaryItem(index: number): void {
    this.salaryItems.removeAt(index);
  }

  getHrModuleValues(): HrModule[] {

   
    var hRModule=Object.values(HrModule).filter(value => typeof value === 'number') as HrModule[];
    
    return hRModule
        
       
      }

  onsubmit(){

    this.addSalaryForm.value.addedBy=this.userId;
    this.salarypayslipservice.AddSalary(this.addSalaryForm.value).subscribe(res=>{
      if(res){
        this.toastr.success("added suceesfully")
      }
    },error=>{
      this.toastr.error("faild added")
    })
  }

  }


