import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { TimesheetRecordComponent } from './timesheet-record/timesheet-record.component';
import { TimesheetRecordDetailComponent } from './timesheet-record-detail/timesheet-record-detail.component';
import { TimesheetRecordAddComponent } from './timesheet-record-add/timesheet-record-add.component';
import { TimesheetRecordEditComponent } from './timesheet-record-edit/timesheet-record-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';


const routes: Routes = [
  {
    path: '',
    component: TimesheetRecordComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetrecord', permissionType: 'View' }


  },


  {
    path: 'detail/:id', component: TimesheetRecordDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetrecord', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: TimesheetRecordEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetrecord', permissionType: 'Edit' }
  },

  {
    path: 'add', component: TimesheetRecordAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetrecord', permissionType: 'Insertion' }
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
export class TimesheetRecordRoutingModule { }
