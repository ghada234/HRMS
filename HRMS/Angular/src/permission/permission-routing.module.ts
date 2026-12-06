import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { PermissionComponent } from './permission/permission.component';
import { PermissionDetailComponent } from './permission-detail/permission-detail.component';
import { PemissionEditComponent } from './pemission-edit/pemission-edit.component';
import { PermissionAddComponent } from './permission-add/permission-add.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
const routes: Routes = [
  {
    path: '',
    component: PermissionComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'permission', permissionType: 'View' }


  },

  {
    path: 'detail/:id', component: PermissionDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'permission', permissionType: 'View' }
  },
  {
    path: 'edit/:id', component: PemissionEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'permission', permissionType: 'Edit' }
  },
  {
    path: "add", component: PermissionAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'permission', permissionType: 'Insertion' }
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
export class PermissionRoutingModule { }
