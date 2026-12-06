import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { TimesheetPhaseComponent } from './timesheet-phase/timesheet-phase.component';
import { TimesheetPhaseDetailComponent } from './timesheet-phase-detail/timesheet-phase-detail.component';
import { TimesheetPhaseAddComponent } from './timesheet-phase-add/timesheet-phase-add.component';
import { TimePhaseEditComponent } from './time-phase-edit/time-phase-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';

const routes: Routes = [
  {
    path: '',
    component: TimesheetPhaseComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetphase', permissionType: 'View' }


  },


  {
    path: 'detail/:id', component: TimesheetPhaseDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetphase', permissionType: 'View' }

  },

  {
    path: 'edit/:id', component: TimePhaseEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetphase', permissionType: 'Edit' }

  },

  {
    path: 'add', component: TimesheetPhaseAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'timesheetphase', permissionType: 'Insertion' }

  },
]

@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class TimesheetPhaseRoutingModule { }
