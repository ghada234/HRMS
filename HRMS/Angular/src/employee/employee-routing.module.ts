import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeComponent } from './employee/employee.component';
import { RouterModule, Routes } from '@angular/router';
import { EmployeeDetailComponent } from './employee-detail/employee-detail.component';
import { EmployeeAddComponent } from './employee-add/employee-add.component';
import { EmployeeEditComponent } from './employee-edit/employee-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';


const routes: Routes = [
  {
    path: '',
    component: EmployeeComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employee', permissionType: 'View' }

  },

  {
    path: 'detail/:id', component: EmployeeDetailComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employee', permissionType: 'View' }

  },
  {
    path: 'edit/:id', component: EmployeeEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employee', permissionType: 'Edit' }

  },
  {
    path: 'add', component: EmployeeAddComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employee', permissionType: 'Insertion' }
  },



];


@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)

  ],
  exports: [RouterModule],
})
export class EmployeeRoutingModule { }
