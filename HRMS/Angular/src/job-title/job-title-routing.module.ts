import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { JobTitleComponent } from './job-title/job-title.component';
import { JobTitleDetailComponent } from './job-title-detail/job-title-detail.component';
import { JobtitleAddComponent } from './jobtitle-add/jobtitle-add.component';
import { JobTitleEditComponent } from './job-title-edit/job-title-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';


const routes: Routes = [
  {
    path: '',
    component: JobTitleComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'jobtitle', permissionType: 'View' }


  },

  {
    path: 'add',
    component: JobtitleAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'jobtitle', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: JobTitleDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'jobtitle', permissionType: 'View' }
  },
  {
    path: 'edit/:id', component: JobTitleEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'jobtitle', permissionType: 'Edit' }
  },
]


@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class JobTitleRoutingModule { }
