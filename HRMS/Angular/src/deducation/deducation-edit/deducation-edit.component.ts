import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Deducation } from 'src/app/models/Deducation';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { DeducationService } from '../deducation.service';

@Component({
  selector: 'app-deducation-edit',
  templateUrl: './deducation-edit.component.html',
  styleUrls: ['./deducation-edit.component.css']
})
export class DeducationEditComponent implements OnInit {

  dateCustomClasses: DatepickerDateCustomClasses[]=[];
  constructor(private deducationservice:DeducationService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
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
   
    this.createeditdeducationForm()
    this.getEmployeeList()
    this.getdeducationbyid()
  }
  public bsConfig: Partial<BsDatepickerConfig> = {
    containerClass: 'theme-dark-blue',
    showWeekNumbers: false,
    dateInputFormat: 'YYYY-MM-DD',

    
  
  };
  
  AdddeducationForm: FormGroup;
  userId:number;
  employeeList:EmployeeDetail[];
 
  deducation:Deducation;

  createeditdeducationForm() {


    this.AdddeducationForm = new FormGroup({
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

  getdeducationbyid(){
    this.deducationservice.getdeducationByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.deducation=res;
        this.InitilizeForm();
      }
    })
  }


  InitilizeForm(){
    this. AdddeducationForm.get('title').reset(this.deducation.title);
    this. AdddeducationForm.get('employeeId').reset(this.deducation?.employeeId);
    this. AdddeducationForm.get('describtion').reset(this.deducation?.describtion);
    this. AdddeducationForm.get('date').reset(new Date (this.deducation?.date));
    this. AdddeducationForm.get('amount').reset(this.deducation?.amount);

  }
  onsubmit(){
    this.deducationservice.EditEmployeededucation(+this.route.snapshot.paramMap.get("id"),this. AdddeducationForm.value).subscribe(res=>{
      if(res){
        this.toastr.success("updated successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })
  }


}
