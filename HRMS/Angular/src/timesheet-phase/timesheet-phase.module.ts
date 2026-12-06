import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TimesheetPhaseComponent } from './timesheet-phase/timesheet-phase.component';
import { TimesheetPhaseDetailComponent } from './timesheet-phase-detail/timesheet-phase-detail.component';
import { TimesheetPhaseAddComponent } from './timesheet-phase-add/timesheet-phase-add.component';
import { RouterModule } from '@angular/router';
import { TimesheetPhaseRoutingModule } from './timesheet-phase-routing.module';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { ReactiveFormsModule } from '@angular/forms';
import { TimePhaseEditComponent } from './time-phase-edit/time-phase-edit.component';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    TimesheetPhaseComponent,
    TimesheetPhaseDetailComponent,
    TimesheetPhaseAddComponent,
    TimePhaseEditComponent,
    
    

  ],
  imports: [
    CommonModule,RouterModule,SharedModule,ReactiveFormsModule,NgxDatatableModule,

    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],exports:[TimesheetPhaseRoutingModule,]
})
export class TimesheetPhaseModule { }
