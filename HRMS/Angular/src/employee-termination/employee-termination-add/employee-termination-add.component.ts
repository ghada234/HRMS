import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeTerminationService } from '../employee-termination.service';

@Component({
  selector: 'app-employee-termination-add',
  templateUrl: './employee-termination-add.component.html',
  styleUrls: ['./employee-termination-add.component.css']
})
export class EmployeeTerminationAddComponent implements OnInit {
  employeeList:EmployeeDetail[]
userId:number;
dateCustomClasses: DatepickerDateCustomClasses[]=[];

  constructor(private terminationservice:EmployeeTerminationService,private router:Router,private toastr:ToastrService
    ,private employeeService:EmployeeService,private securityservice:SecurityService,private translate:TranslateService
    ) { 

      this.dateCustomClasses = [
        { date: new Date(), classes: ['bg-warning'] },
  
      ];
    }
    public bsConfig: Partial<BsDatepickerConfig> = {
      containerClass: 'theme-dark-blue',
      showWeekNumbers: false,
      dateInputFormat: 'YYYY-MM-DD',
    
      
    
    };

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
    this.createTerminationForm();
    this.getEmployeeList()
  }

  addTerminationForm:FormGroup;

  createTerminationForm(){

    this.addTerminationForm = new FormGroup({
      title: new FormControl('', Validators.required),
      empIds:new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
    
    });
    


  }
  get employeeControl() {
    return this.addTerminationForm.get('empIds');
  }

  getEmployeeList(){
    this.employeeService.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }

  onsubmit(){
    this.addTerminationForm.value.addedBy=this.userId;
   
    this.terminationservice.AddTerminationt(this.addTerminationForm.value).subscribe(res=>{
      if(res){
        var terminationList=this.terminationservice.geterminationlist()
        terminationList.push(res);
        this.terminationservice.settermination(res);
        this.router.navigateByUrl("layout/termination")

        this.toastr.success("Termination Added Suceesfully");
      }
    }, error=>{
      this.toastr.error("termination adding faild")
    })

  }



}
