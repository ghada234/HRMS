import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { EmployeeComplaintComponent } from './employee-complaint/employee-complaint.component';
import { EmployeeComplaintAddComponent } from './employee-complaint-add/employee-complaint-add.component';
import { EmployeeComplaintDetailComponent } from './employee-complaint-detail/employee-complaint-detail.component';
import { EmployeeComplaintEditComponent } from './employee-complaint-edit/employee-complaint-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';


const routes: Routes = [
  {
    path: '',
    component: EmployeeComplaintComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'complaint', permissionType: 'View' }


  }, {
    path: "add",
    component: EmployeeComplaintAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'complaint', permissionType: 'Insertion' }

  },

  {
    path: 'detail/:id', component: EmployeeComplaintDetailComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'complaint', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: EmployeeComplaintEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'complaint', permissionType: 'Edit' }
  },

]


@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [
    RouterModule
  ]
})
export class EmployeeComplaintRoutingModule { }
