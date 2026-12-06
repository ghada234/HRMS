import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Bonus } from 'src/app/models/Bonus';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { BonusService } from '../bonus.service';

@Component({
  selector: 'app-bonus-add',
  templateUrl: './bonus-add.component.html',
  styleUrls: ['./bonus-add.component.css']
})
export class BonusAddComponent implements OnInit {

  dateCustomClasses: DatepickerDateCustomClasses[]=[];

  constructor(private Bonussrvice:BonusService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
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
    
    addBonusForm: FormGroup;
    userId:number;
    employeeList:EmployeeDetail[];
    BonusList:Bonus[]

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


    this.addBonusForm= new FormGroup({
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
    this.addBonusForm.value.addedBy=this.userId;
  

    this.Bonussrvice.AddEmployeeBonusL(this.addBonusForm.value).subscribe(res=>{
      if(res){
        this.BonusList=res;
       
        this.toastr.success("bouns Added Successfully")
        this.router.navigateByUrl("layout/bonus");

      }
    },error=>{
      this.toastr.error("Failing Add Bonus")
    })
   
  
    
  }

}
