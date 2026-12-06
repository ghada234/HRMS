import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { SalarypayslipComponent } from './salarypayslip/salarypayslip.component';
import { SalaryDetailComponent } from 'src/salary/salary-detail/salary-detail.component';
import { SalarypayslipAddComponent } from './salarypayslip-add/salarypayslip-add.component';
import { SalaryEditComponent } from 'src/salary/salary-edit/salary-edit.component';
import { SalarypayslipEditComponent } from './salarypayslip-edit/salarypayslip-edit.component';
import { SalarypayslipDetailComponent } from './salarypayslip-detail/salarypayslip-detail.component';


const routes: Routes = [
  {
    path: '',
    component: SalarypayslipComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salarypayslip', permissionType: 'View' }


  },


  {
    path: 'detail/:id', component: SalarypayslipDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salarypayslip', permissionType: 'View' }
  },

  {
    path: 'add', component: SalarypayslipAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salarypayslip', permissionType: 'Insertion' }
  },

  {
    path: 'edit/:id', component: SalarypayslipEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'salarypayslip', permissionType: 'Edit' }
  },

]

@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class SalarypayslipRoutingModule { }
