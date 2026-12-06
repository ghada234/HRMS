import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { DataTableBodyCellComponent } from '@swimlane/ngx-datatable';
import { BsDatepickerConfig, DatepickerDateCustomClasses } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { JobTitle } from 'src/app/models/JobTitle';
import { JobTitleRoutingModule } from 'src/job-title/job-title-routing.module';
import { JobTitleService } from 'src/job-title/job-title.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeService } from '../employee.service';

@Component({
  selector: 'app-employee-add',
  templateUrl: './employee-add.component.html',
  styleUrls: ['./employee-add.component.css']
})
export class EmployeeAddComponent implements OnInit {

  constructor(private employeesevice: EmployeeService, private router: Router, private toastr: ToastrService,private securityservice:SecurityService,private translate:TranslateService,private jobTitleService:JobTitleService) { 


    this.dateCustomClasses = [
      { date: new Date(), classes: ['bg-warning'] },

    ];
  }

  addEmployeeForm: FormGroup;
  userId:number;
  jobtitlelist:JobTitle[];
  dateCustomClasses: DatepickerDateCustomClasses[];
  public bsConfig: Partial<BsDatepickerConfig> = {
    containerClass: 'theme-dark-blue',
    showWeekNumbers: false,
    dateInputFormat: 'YYYY-MM-DD',
    
 
  };
  genderList = [
    { name: 'Male', value: 1 },
    { name: 'Female', value: 2 },

  ];

  matrialStatusList = [
    { name: 'Single', value: 1 },
    { name: 'Married', value: 2 },
    { name: 'Divorced', value: 3 },
    { name: 'Separated', value: 4 },
    { name: 'In-relation-ship', value: 5 },
    { name: 'Engaged', value: 6 },

  ];
  countrylist: any;

  ngOnInit(): void {
    this.CreateProductForm();
    this.getCountries();
    this.getJobTitleList()
  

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

  }

  CreateProductForm() {
    this.addEmployeeForm = new FormGroup({
      firstName: new FormControl("", Validators.required),
      middleName: new FormControl(""),
      lastName: new FormControl("", Validators.required),
      birthDate: new FormControl("", Validators.required),
      password: new FormControl("", Validators.required),
      email: new FormControl("", Validators.required),
      city: new FormControl("", Validators.required),
      address: new FormControl("", Validators.required),
      province: new FormControl("", Validators.required),
      homePhoneNumber: new FormControl("", Validators.required),
      mobileNumber: new FormControl("", Validators.required),
      officePhoneNumber: new FormControl("", Validators.required),
      emergancyContactPersonName: new FormControl("", Validators.required),
      emergancyContactPersonMobile: new FormControl("", Validators.required),
      ///////////////////////////


      ///////////////
      gender: new FormControl("", Validators.required),
      martialStatus: new FormControl("", Validators.required),
      countryId: new FormControl("", Validators.required),
      JobTitleIds:new FormControl("", Validators.required),
    





    })

  }

  get genderControl() {
    return this.addEmployeeForm.get('gender');
  }
  get counteyControl() {
    return this.addEmployeeForm.get('countryId');
  }
  get martialControl() {
    return this.addEmployeeForm.get('martialStatus');
  }
  get  JobtitleControl() {
    return this.addEmployeeForm.get('JobTitleIds');
  }

  //get countries
  getCountries() {
    this.employeesevice.GetCountries().subscribe(res => {
      if (res) {
        console.log(res)
        this.countrylist = res;
      }
    }, error => {
      console.log(error);
    });

  }
  getJobTitleList(){
    this.jobTitleService. getMenuItem().subscribe(res=>{
   if(res){
    console.log(res);
    this.jobtitlelist=res;
   }
    })
  }
  onsubmit() {
    console.log(this.addEmployeeForm.value)
    this.addEmployeeForm.value.addedBy=this.userId;
    this.employeesevice.InsertNewEmployee(this.addEmployeeForm.value).subscribe(res => {
      if (res) {


        var empList = this.employeesevice.getemployee();
        empList.push(res);
        this.employeesevice.setemployee(empList)

        this.toastr.success("Employee added sucessufly")
        this.router.navigateByUrl("layout/employee");
      }
    }, error => {
      console.log(error)
    }
    )

  }
 

}
