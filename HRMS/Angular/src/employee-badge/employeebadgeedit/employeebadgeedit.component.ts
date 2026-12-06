import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { EmployeeBadge } from 'src/app/models/EmployeeBadge';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { BadgeType } from 'src/app/models/Enum/BadgeType';
import { EmployeeService } from 'src/employee/employee.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeebadgeService } from '../employeebadge.service';

@Component({
  selector: 'app-employeebadgeedit',
  templateUrl: './employeebadgeedit.component.html',
  styleUrls: ['./employeebadgeedit.component.css']
})
export class EmployeebadgeeditComponent implements OnInit {

  AddBadge:FormGroup;
  employeeList:EmployeeDetail[]

  constructor(private emplyeebadge:EmployeebadgeService,private securityservice:SecurityService,private translate:TranslateService,
    private employeeservice:EmployeeService,private toastr:ToastrService,private route:ActivatedRoute) { }

employeebadge:EmployeeBadge;
  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.createEmpBadgeForm();
    this.getBadgeById();
    this.getEmployeeList()

  }

  createEmpBadgeForm() {


    this.AddBadge = new FormGroup({
      type: new FormControl('', Validators.required),
      toEmployeeId: new FormControl('', Validators.required),
    
    });


  }

  getEmployeeList(){
    this.employeeservice.getEmployees().subscribe(res=>{
      if(res){
        this.employeeList=res;
      }
    })
  }

  InitilizeForm(){
    this.AddBadge.get('type').reset(this.employeebadge?.type);
    this.AddBadge.get('toEmployeeId').reset(this.employeebadge?.toEmployeeId);

  }


  getBadgeById(){
    this.emplyeebadge.getBadgebyid(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.employeebadge=res;
        this.InitilizeForm()
      }
    },error=>{
      console.log(error)
    })
  }

  onsubmit(){
    this.emplyeebadge.editBadgebyid(+this.route.snapshot.paramMap.get("id"),this.AddBadge.value).subscribe(res=>{
      if(res){
        this.toastr.success("edit Badge suceefuly")
      }
    },error=>{
      this.toastr.error("faild Edit Badge")
    })
  }

  getBadgeTypeValues(): BadgeType[] {

   
    var exittypes=Object.values(BadgeType).filter(value => typeof value === 'number') as BadgeType[];
    
    return exittypes
        
       
      }
}


