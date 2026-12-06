import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { BadgeType } from 'src/app/models/Enum/BadgeType';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeebadgeService } from '../employeebadge.service';

@Component({
  selector: 'app-employeebadge-add',
  templateUrl: './employeebadge-add.component.html',
  styleUrls: ['./employeebadge-add.component.css']
})
export class EmployeebadgeAddComponent implements OnInit {
AddBadge:FormGroup;
userId:number;
employeeList: EmployeeDetail[]
  constructor(private emplyeebadge:EmployeebadgeService,private securityservice:SecurityService,private translate:TranslateService,
    private employeeservice:EmployeeService,private toastr:ToastrService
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
this.getEmployeeList()
    this.createEmpBadgeForm();
  }


  createEmpBadgeForm() {


    this.AddBadge = new FormGroup({
      type: new FormControl('', Validators.required),
      toEmployeeId: new FormControl(null, Validators.required),
    
    });


  }
  
  get employeeControl() {
    return this.AddBadge.get('toEmployeeId');
  }

  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }


  onsubmit(){
    this.AddBadge.value.addedBy=+this.userId;
    this.emplyeebadge.Addbadge(this.AddBadge.value).subscribe(res=>{
      if(res){
        this.toastr.success("Badge Added Succssfully")
      }
    },error=>{
      this.toastr.error("Badge aDD fAILD");
    })

  }

  getBadgeTypeValues(): BadgeType[] {

   
    var exittypes=Object.values(BadgeType).filter(value => typeof value === 'number') as BadgeType[];
    
    return exittypes
        
       
      }

      get badgetypeControl() {
        return this.AddBadge.get('type');
      }


}
