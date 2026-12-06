import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TimesheetRecordComponent } from './timesheet-record/timesheet-record.component';
import { TimesheetRecordAddComponent } from './timesheet-record-add/timesheet-record-add.component';
import { TimesheetRecordDetailComponent } from './timesheet-record-detail/timesheet-record-detail.component';
import { RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { TimesheetRecordRoutingModule } from './timesheet-record-routing.module';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { TimesheetRecordEditComponent } from './timesheet-record-edit/timesheet-record-edit.component';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    TimesheetRecordComponent,
    TimesheetRecordAddComponent,
    TimesheetRecordDetailComponent,
    TimesheetRecordEditComponent
  ],
  imports: [
    CommonModule, RouterModule,ReactiveFormsModule,SharedModule,BsDatepickerModule,NgxDatatableModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[
    TimesheetRecordRoutingModule
  ]
})
export class TimeSheetRecordModule { }
