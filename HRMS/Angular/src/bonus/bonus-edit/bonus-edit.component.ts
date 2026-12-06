import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Bonus } from 'src/app/models/Bonus';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { BonusService } from '../bonus.service';

@Component({
  selector: 'app-bonus-edit',
  templateUrl: './bonus-edit.component.html',
  styleUrls: ['./bonus-edit.component.css']
})
export class BonusEditComponent implements OnInit {

  dateCustomClasses: DatepickerDateCustomClasses[]=[];
  constructor(private Bonusservice:BonusService,private employeeservice:EmployeeService,private toastr:ToastrService,private router:Router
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
   
    this.createeditBonusForm()
    this.getEmployeeList()
    this.getBonusbyid()
  }
  public bsConfig: Partial<BsDatepickerConfig> = {
    containerClass: 'theme-dark-blue',
    showWeekNumbers: false,
    dateInputFormat: 'YYYY-MM-DD',

    
  
  };
  
  AddBonusForm: FormGroup;
  userId:number;
  employeeList:EmployeeDetail[];
 
  Bonus:Bonus;

  createeditBonusForm() {


    this.AddBonusForm = new FormGroup({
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

  getBonusbyid(){
    this.Bonusservice.getBonusByid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        this.Bonus=res;
        this.InitilizeForm();
      }
    })
  }


  InitilizeForm(){
    this. AddBonusForm.get('title').reset(this.Bonus.title);
    this. AddBonusForm.get('employeeId').reset(this.Bonus?.employeeId);
    this. AddBonusForm.get('describtion').reset(this.Bonus?.describtion);
    this. AddBonusForm.get('date').reset(new Date (this.Bonus?.date));
    this. AddBonusForm.get('amount').reset(this.Bonus?.amount);

  }
  onsubmit(){
    this.Bonusservice.EditEmployeeBonus(+this.route.snapshot.paramMap.get("id"),this. AddBonusForm.value).subscribe(res=>{
      if(res){
        this.toastr.success("updated successfully")
      }
    },error=>{
      this.toastr.error("updating faild")
    })
  }



}
