import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SalaryComponent } from './salary/salary.component';
import { SalaryAddComponent } from './salary-add/salary-add.component';
import { SalaryEditComponent } from './salary-edit/salary-edit.component';
import { SalaryDetailComponent } from './salary-detail/salary-detail.component';
import { RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

import { NgSelectModule } from '@ng-select/ng-select';
import { SalaryRoutingModule } from './salary-routing.module';




@NgModule({
  declarations: [
    SalaryComponent,
    SalaryAddComponent,
    SalaryEditComponent,
    SalaryDetailComponent
  ],
  imports: [
    CommonModule,RouterModule,ReactiveFormsModule,SharedModule,NgSelectModule,NgxDatatableModule,BsDatepickerModule,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[SalaryRoutingModule]
})
export class SalaryModule { }
