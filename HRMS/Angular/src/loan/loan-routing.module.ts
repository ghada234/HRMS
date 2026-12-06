import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { LoanComponent } from './loan/loan.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { LoanAddComponent } from './loan-add/loan-add.component';
import { LoanDetailComponent } from './loan-detail/loan-detail.component';
import { LoanEditComponent } from './loan-edit/loan-edit.component';


const routes: Routes = [
  {
    path: '',
    component: LoanComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'loan', permissionType: 'View' }


  }, {
    path: "add",
    component: LoanAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'loan', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: LoanDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'loan', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: LoanEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'loan', permissionType: 'Edit' }
  },

]


@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class LoanRoutingModule { }
