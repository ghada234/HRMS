import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { EmployeememoComponent } from './employeememo/employeememo.component';
import { EmployeememoAddComponent } from './employeememo-add/employeememo-add.component';
import { EmployeememoDetailComponent } from './employeememo-detail/employeememo-detail.component';
import { EmployeeEditComponent } from 'src/employee/employee-edit/employee-edit.component';
import { EmployeememoEditComponent } from './employeememo-edit/employeememo-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';

const routes: Routes = [
  {
    path: '',
    component: EmployeememoComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeememo', permissionType: 'View' }


  }, {
    path: "add",
    component: EmployeememoAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeememo', permissionType: 'Insertion' }

  },

  {
    path: 'detail/:id', component: EmployeememoDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeememo', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: EmployeememoEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeememo', permissionType: 'Edit' }
  },

]

@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class EmployeememoRoutingModule { }
