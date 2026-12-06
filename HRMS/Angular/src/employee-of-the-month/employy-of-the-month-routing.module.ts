import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { EmployeeOfMonthComponent } from './employee-of-month/employee-of-month.component';
import { EmployeeOfTheMonthAddComponent } from './employee-of-the-month-add/employee-of-the-month-add.component';


const routes: Routes = [
  {
    path: '',
    component:  EmployeeOfMonthComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'empofmontht', permissionType: 'View' }


  }, {
    path: "add",
    component: EmployeeOfTheMonthAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'empofmonth', permissionType: 'Insertion' }

  },



]


@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class EmployyOfTheMonthRoutingModule { }
