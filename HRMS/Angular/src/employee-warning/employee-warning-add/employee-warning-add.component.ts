import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeWarningService } from '../employee-warning.service';

@Component({
  selector: 'app-employee-warning-add',
  templateUrl: './employee-warning-add.component.html',
  styleUrls: ['./employee-warning-add.component.css']
})
export class EmployeeWarningAddComponent implements OnInit {
  addWarningForm:FormGroup;
  employeeList:EmployeeDetail[]
  userId:number;

  constructor(private waningservice:EmployeeWarningService,private employeeservice:EmployeeService,private router:Router,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService
    ) { }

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
    this.createWarningForm();
    this.getEmployeeList()
  }

  createWarningForm(){

    this.addWarningForm = new FormGroup({
      title: new FormControl('', Validators.required),
      empIds:new FormControl('', Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
    
    });
    


  }

  get employeeControl() {
    return this.addWarningForm.get('empIds');
  }

  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    },error=>{
      console.log(error)
    })
  }

  onsubmit(){
    this.addWarningForm.value.addedBy=this.userId;
    this.waningservice.AddWarning(this.addWarningForm.value).subscribe(res=>{
      if(res){
        console.log(this.addWarningForm.value)
        var warningList=this.waningservice.getwarninglist();
        warningList.push(res);
        this.waningservice.setwarning(warningList);

        this.toastr.success("Warning Added Suceesfully");
        this.router.navigateByUrl("layout/warning")
      }
    }, error=>{
      this.toastr.error("warning adding faild")
    })

  }





}
