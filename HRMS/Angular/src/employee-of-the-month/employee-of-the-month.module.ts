import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeOfTheMonthAddComponent } from './employee-of-the-month-add/employee-of-the-month-add.component';
import { EmployeeOfMonthComponent } from './employee-of-month/employee-of-month.component';
import { RouterModule } from '@angular/router';
import { HttpLoaderFactory, SharedModule } from 'src/app/Shared/shared.module';
import { EmployyOfTheMonthRoutingModule } from './employy-of-the-month-routing.module';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    EmployeeOfTheMonthAddComponent,
    EmployeeOfMonthComponent
  ],
  imports: [
    CommonModule,RouterModule,SharedModule,NgxDatatableModule,ReactiveFormsModule,BsDatepickerModule,NgSelectModule,

    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[EmployyOfTheMonthRoutingModule]
})
export class EmployeeOfTheMonthModule { }
