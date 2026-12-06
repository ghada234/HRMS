import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { ComissionComponent } from './comission/comission.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { ComissionAddComponent } from './comission-add/comission-add.component';
import { ComissionDetailComponent } from './comission-detail/comission-detail.component';
import { ComissionEditComponent } from './comission-edit/comission-edit.component';

const routes: Routes = [
  {
    path: '',
    component: ComissionComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'commission', permissionType: 'View' }


  }, {
    path: "add",
    component: ComissionAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'commission', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: ComissionDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'commission', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: ComissionEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'commission', permissionType: 'Edit' }
  },

]


@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class ComissionRoutingModule { }
