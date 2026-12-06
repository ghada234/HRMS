import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { DeducationComponent } from './deducation/deducation.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { DeducationAddComponent } from './deducation-add/deducation-add.component';
import { DeducationDetailComponent } from './deducation-detail/deducation-detail.component';
import { DeducationEditComponent } from './deducation-edit/deducation-edit.component';

const routes: Routes = [
  {
    path: '',
    component: DeducationComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'deducation', permissionType: 'View' }


  }, {
    path: "add",
    component: DeducationAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'deducation', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: DeducationDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'deducation', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: DeducationEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'deducation', permissionType: 'Edit' }
  },

]

@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class DeducationRoutingModule { }
