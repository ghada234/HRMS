import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { ProjectComponent } from './project/project.component';
import { ProjectDetailComponent } from './project-detail/project-detail.component';
import { ProjectAddComponent } from './project-add/project-add.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { ProjectEditComponent } from './project-edit/project-edit.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'project', permissionType: 'View' }


  },


  {
    path: 'detail/:id', component: ProjectDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'project', permissionType: 'View' }
  },

  {
    path: 'add', component: ProjectAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'project', permissionType: 'Insertion' }
  },

  {
    path: 'edit/:id', component: ProjectEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'project', permissionType: 'Edit' }
  },




]



@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ], exports: [
    RouterModule
  ]
})
export class ProjectRoutingModule { }
