import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { RouterModule, Routes } from '@angular/router';
import { EmployeebadgeedetailComponent } from './employeebadgeedetail/employeebadgeedetail.component';
import { EmployeebadgeeditComponent } from './employeebadgeedit/employeebadgeedit.component';
import { EmployeebadgeAddComponent } from './employeebadge-add/employeebadge-add.component';
const routes: Routes = [
  

  {
    path: 'detail/:id', component: EmployeebadgeedetailComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'empbadge', permissionType: 'View' }

  },
  {
    path: 'edit/:id', component: EmployeebadgeeditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'empbadge', permissionType: 'Edit' }

  },
  {
    path: 'add', component: EmployeebadgeAddComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'empbadge', permissionType: 'Insertion' }
  },



];


@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class EmployeebadgeRoutingModule { }
