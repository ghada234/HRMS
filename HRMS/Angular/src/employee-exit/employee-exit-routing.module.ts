import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { EmployeeExitAddComponent } from './employee-exit-add/employee-exit-add.component';
import { EmployeeExitComponent } from './employee-exit/employee-exit.component';
import { EmployeeExitDetailComponent } from './employee-exit-detail/employee-exit-detail.component';
import { EmployeeExitEditComponent } from './employee-exit-edit/employee-exit-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';



const routes: Routes = [
  {
    path: '',
    component: EmployeeExitComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeexit', permissionType: 'View' }


  }, {
    path: "add",
    component: EmployeeExitAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeexit', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: EmployeeExitDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeexit', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: EmployeeExitEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'employeexit', permissionType: 'Edit' }
  },

]

@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class EmployeeExitRoutingModule { }
