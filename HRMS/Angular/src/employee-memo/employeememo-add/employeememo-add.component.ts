import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeememoService } from '../employeememo.service';

@Component({
  selector: 'app-employeememo-add',
  templateUrl: './employeememo-add.component.html',
  styleUrls: ['./employeememo-add.component.css']
})
export class EmployeememoAddComponent implements OnInit {



  constructor(private memoservice:EmployeememoService, private employeeservice:EmployeeService,private toastr:ToastrService,
    private securityservice:SecurityService,private translate:TranslateService
    ,private router:Router
    ) { }

  AddMemoForm:FormGroup;
  employeeList:EmployeeDetail[]
  userId:number;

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
   
    this.CreateMemoForm();

    this.getEmployeeList()
  }

  CreateMemoForm()
  {
    this.AddMemoForm = new FormGroup({
      title: new FormControl('', Validators.required),
      fromEmployeeId: new FormControl(null, Validators.required),
      describtion: new FormControl('', Validators.required),
      date: new FormControl('', Validators.required),
      empIds: new FormControl(null, Validators.required),
    
    });

  }
  get  fromemployeeControl() {
    return this.AddMemoForm.get('fromEmployeeId');
  }
  get employeeControl() {
    return this.AddMemoForm.get('empIds');
  }

  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }

  onsubmit(){
    this.AddMemoForm.value.addedBy=this.userId;
    this.memoservice.AddEmployeeMemo(this.AddMemoForm.value).subscribe(res=>{
      if(res){
        var memoList=this.memoservice.getemplyeememolis();
        memoList.push(res);
        this.memoservice.setemplyeememolist(memoList);
        this.toastr.success("Memo Added Sucessfully");
        this.router.navigateByUrl("layout/employeememo")
        
        
      }
    })
  }

}
