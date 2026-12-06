import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule, Routes } from '@angular/router';
import { EmployeeWarningComponent } from './employee-warning/employee-warning.component';
import { EmployeeWarningAddComponent } from './employee-warning-add/employee-warning-add.component';
import { EmployeeWarningDetailComponent } from './employee-warning-detail/employee-warning-detail.component';
import { EmployeeWarningEditComponent } from './employee-warning-edit/employee-warning-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';


const routes: Routes = [
  {
    path: '',
    component: EmployeeWarningComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'warning', permissionType: 'View' }


  }, {
    path: "add",
    component: EmployeeWarningAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'warning', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: EmployeeWarningDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'warning', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: EmployeeWarningEditComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'warning', permissionType: 'Edit' }
  },

]


@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class EmployeeWarningRoutingModule { }
