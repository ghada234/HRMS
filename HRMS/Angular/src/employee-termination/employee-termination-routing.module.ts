import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { EmployeeTerminationComponent } from './employee-termination/employee-termination.component';
import { EmployeeTerminationAddComponent } from './employee-termination-add/employee-termination-add.component';
import { EmployeeTerminationDetailComponent } from './employee-termination-detail/employee-termination-detail.component';
import { EmployeeExitEditComponent } from 'src/employee-exit/employee-exit-edit/employee-exit-edit.component';
import { EmployeeTerminationEditComponent } from './employee-termination-edit/employee-termination-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';


const routes: Routes = [
  {
    path: '',
    component: EmployeeTerminationComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'termination', permissionType: 'View' }


  }, {
    path: "add",
    component: EmployeeTerminationAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'termination', permissionType: 'Insertion' }

  },

  {
    path: 'detail/:id', component: EmployeeTerminationDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'termination', permissionType: 'View' }


  },

  {
    path: 'edit/:id', component: EmployeeTerminationEditComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'termination', permissionType: 'Edit' }
  },

]



@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes),
  ],
  exports: [RouterModule]

})
export class EmployeeTerminationRoutingModule { }
