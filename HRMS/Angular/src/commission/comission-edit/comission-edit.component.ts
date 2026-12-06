import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Commission } from 'src/app/models/Comission';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { ComissionService } from '../comission.service';

@Component({
  selector: 'app-comission-edit',
  templateUrl: './comission-edit.component.html',
  styleUrls: ['./comission-edit.component.css']
})
export class ComissionEditComponent implements OnInit {
  dateCustomClasses: DatepickerDateCustomClasses[]=[];
  constructor(private comervice:ComissionService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
    ,private translate:TranslateService,private securityservice:SecurityService,private route:ActivatedRoute) { 

      this.dateCustomClasses = [
        { date: new Date(), classes: ['bg-warning'] },
  
      ];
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
   
    this.createaddComForm()
    this.getEmployeeList()
    this.getcombyid()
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
  commission:Commission;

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

  getcombyid(){
    this.comervice.getComByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.commission=res;
        this.InitilizeForm();
      }
    })
  }


  InitilizeForm(){
    this.AddComForm.get('title').reset(this.commission.title);
    this.AddComForm.get('employeeId').reset(this.commission?.employeeId);
    this.AddComForm.get('describtion').reset(this.commission?.describtion);
    this.AddComForm.get('date').reset(new Date (this.commission?.date));
    this.AddComForm.get('amount').reset(this.commission?.amount);

  }
  onsubmit(){
    this.comervice.EditEmployeeCom(+this.route.snapshot.paramMap.get("id"),this.AddComForm.value).subscribe(res=>{
      if(res){
        this.toastr.success("updated successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })
  }


}


