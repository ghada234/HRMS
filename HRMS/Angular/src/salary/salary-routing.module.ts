import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { SalaryComponent } from './salary/salary.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { SalaryDetailComponent } from './salary-detail/salary-detail.component';
import { SalaryAddComponent } from './salary-add/salary-add.component';
import { SalaryEditComponent } from './salary-edit/salary-edit.component';

const routes: Routes = [
  {
    path: '',
    component: SalaryComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salary', permissionType: 'View' }


  },


  {
    path: 'detail/:id', component: SalaryDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salary', permissionType: 'View' }
  },

  {
    path: 'add', component: SalaryAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salary', permissionType: 'Insertion' }
  },

  {
    path: 'edit/:id', component: SalaryEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salary', permissionType: 'Edit' }
  },




]


@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class SalaryRoutingModule { }
