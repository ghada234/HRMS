import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { MenuItem } from 'src/app/models/MenuItem';
import { EmployeeService } from 'src/employee/employee.service';
import { MenuService } from 'src/menu/menu.service';
import { SecurityService } from 'src/security/security.service';
import { PermissionService } from '../permission.service';

@Component({
  selector: 'app-permission-add',
  templateUrl: './permission-add.component.html',
  styleUrls: ['./permission-add.component.css']
})
export class PermissionAddComponent implements OnInit {
  PemissionAddForm: FormGroup;
  employees: EmployeeDetail[]
  menuitems: MenuItem[];
  userId:number;


  constructor(private employeeSevice: EmployeeService, private menuservice: MenuService,private router:Router, private perissionservice:PermissionService,
    private securityservice:SecurityService,private translate:TranslateService
   ,private toastr:ToastrService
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
    this.getEmployees();
    this.getMenuItems();
    this.createAddermissionForm();
  }

  getEmployees() {
    this.employeeSevice.getEmployees().subscribe(res => {
      if (res) { this.employees = res }
    }, error => {
      console.log(error);
    })
  }
  getMenuItems() {
    this.menuservice.getMenuItem().subscribe(res => {
      if (res) {
        console.log(res)
        this.menuitems = res;

      }

    }, error => {
      console.log(error)
    })

  }

  //create add permission form
  createAddermissionForm() {
    this.PemissionAddForm = new FormGroup({
      MenuItemsId: new FormControl('', Validators.required),
      ToEmployeeId: new FormControl('', Validators.required),
      canView: new FormControl(true, Validators.required),
      canInsert: new FormControl(true, Validators.required),
      canDelete: new FormControl(true, Validators.required),
      canEdit: new FormControl(true, Validators.required),
    });
  }

  onsubmit() {
    this.PemissionAddForm.value.addedBy=this.userId;
    console.log(this.PemissionAddForm.value);
    this.perissionservice.AddPermission(this.PemissionAddForm.value).subscribe(res=>{
      if(res){
       


        var  permissionList=this.perissionservice.getpermission();
        permissionList.push(res);
        this.perissionservice.setpermission(permissionList)
        this.toastr.success("permission Added Successfuly")
        this.router.navigateByUrl("layout/permission");
      }
    },error=>{
      console.log(error)
    });
    

  }
  get toemployeeControl() {
    return this.PemissionAddForm.get('ToEmployeeId');
  }
  get menuitemControl() {
    return this.PemissionAddForm.get('MenuItemsId');
  }

}
