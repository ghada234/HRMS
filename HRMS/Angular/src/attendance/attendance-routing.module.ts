import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { AttendMeComponent } from './attend-me/attend-me.component';
import { LeaveComponent } from './leave/leave.component';
import { AttendanceComponent } from './attendance/attendance.component';

const routes: Routes = [


  {

    path:"",
    component:AttendanceComponent,
  },
  {


    path: "attendme",
    component: AttendMeComponent,
    

  },
  {

    path:"leave",
    component:LeaveComponent,
  }
]

@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class AttendanceRoutingModule { }
