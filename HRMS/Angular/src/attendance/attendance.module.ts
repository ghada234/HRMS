import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AttendMeComponent } from './attend-me/attend-me.component';
import { LeaveComponent } from './leave/leave.component';
import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import {  SharedModule } from 'src/app/Shared/shared.module';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { FileUploadModule } from 'ng2-file-upload';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { AttendanceRoutingModule } from './attendance-routing.module';
import { FullCalendarModule } from '@fullcalendar/angular';
import dayGridPlugin from '@fullcalendar/daygrid';
import { NgSelectModule } from '@ng-select/ng-select';
import { AttendanceComponent } from './attendance/attendance.component';

import { SigninstatusPipe } from 'src/app/Shared/Pipes/signinstatus.pipe';
import { SignoutstatusPipe } from 'src/app/Shared/Pipes/signoutstatus.pipe';



@NgModule({
  declarations: [
    AttendMeComponent,
    LeaveComponent,
    AttendanceComponent,
    SigninstatusPipe,
    SignoutstatusPipe
  
  ],
  imports: [
    CommonModule,RouterModule,NgSelectModule,ReactiveFormsModule,SharedModule,BsDatepickerModule,FileUploadModule ,NgxDatatableModule,BsDropdownModule.forRoot(),

FormsModule,

    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[AttendanceRoutingModule]
})
export class AttendanceModule { }
