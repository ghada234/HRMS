import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { MenuItem } from 'src/app/models/MenuItem';
import { Permssion } from 'src/app/models/Permission';
import { EmployeeService } from 'src/employee/employee.service';
import { MenuService } from 'src/menu/menu.service';
import { SecurityService } from 'src/security/security.service';
import { PermissionService } from '../permission.service';



@Component({
  selector: 'app-pemission-edit',
  templateUrl: './pemission-edit.component.html',
  styleUrls: ['./pemission-edit.component.css']
})
export class PemissionEditComponent implements OnInit {


  PemissionEditForm: FormGroup;
  employees: EmployeeDetail[]
  menuitems: MenuItem[];
  permission:Permssion

  constructor(private employeeSevice: EmployeeService,
     private menuservice: MenuService,private router:Router,
    private route:ActivatedRoute,private permissionservice:PermissionService, private securityservice:SecurityService,private translate:TranslateService
   ,private toastr:ToastrService
    ) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })

    this.createAddermissionForm()
    this.getEmployees();
    this.getMenuItems();
    this.getPermissionById()

  }


  createAddermissionForm() {
    this.PemissionEditForm = new FormGroup({
      menuItemsId: new FormControl('', Validators.required),
      toEmployeeId: new FormControl('', Validators.required),
      canView: new FormControl(true, Validators.required),
      canInsert: new FormControl(true, Validators.required),
      canDelete: new FormControl(true, Validators.required),
      canEdit: new FormControl(true, Validators.required),
    });
  }
  ////// get employees and get menuitesm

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

  getPermissionById(){
    this.permissionservice.getPermissionById(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.permission=res;
        this.initalizePermissionForm()

      }
    },error=>{
      console.log(error);
    })
  }


  initalizePermissionForm(){
    this.PemissionEditForm.get('menuItemsId').reset(this.permission.menuItemsId);
    this.PemissionEditForm.get('toEmployeeId').reset(this.permission.toEmployeeId);
    this.PemissionEditForm.get('canView').reset(this.permission.canView);
    this.PemissionEditForm.get('canInsert').reset(this.permission.canInsert);
    this.PemissionEditForm.get('canDelete').reset(this.permission.canDelete);
    this.PemissionEditForm.get('canEdit').reset(this.permission.canEdit);
  }

  onsubmit(){
    this.permissionservice.EditPermission(+this.route.snapshot.paramMap.get("id"),this.PemissionEditForm.value)
    .subscribe(res=>{
      if(res){
        this.toastr.success("permission updated successfully");
        // this.router.navigateByUrl("layout/permission")
      }
    },error=>{
    this.toastr.error("faild updating")
    })
  

  }
}
