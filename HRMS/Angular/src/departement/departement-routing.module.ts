import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { DepartementComponent } from './departement/departement.component';
import { DepartementAddComponent } from './departement-add/departement-add.component';
import { DepartementDetailComponent } from './departement-detail/departement-detail.component';
import { DepartmentEditComponent } from './department-edit/department-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';

const routes: Routes = [
  {
    path: '',
    component: DepartementComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'department', permissionType: 'View' }


  }, {
    path: "add",
    component: DepartementAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'department', permissionType: 'Insertion' }

  },

  {
    path: 'detail/:id', component: DepartementDetailComponent,

    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'department', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: DepartmentEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'department', permissionType: 'Edit' }
  },

]


@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes),
  ]
  , exports: [RouterModule]
})
export class DepartementRoutingModule { }
