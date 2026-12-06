import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SalarypayslipComponent } from './salarypayslip/salarypayslip.component';
import { SalarypayslipAddComponent } from './salarypayslip-add/salarypayslip-add.component';
import { SalarypayslipEditComponent } from './salarypayslip-edit/salarypayslip-edit.component';
import { SalarypayslipDetailComponent } from './salarypayslip-detail/salarypayslip-detail.component';


import { RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';

import { NgSelectModule } from '@ng-select/ng-select';
import { SalaryRoutingModule } from 'src/salary/salary-routing.module';
import { SalarypayslipRoutingModule } from './salarypayslip-routing.module';

@NgModule({
  declarations: [
    SalarypayslipComponent,
    SalarypayslipAddComponent,
    SalarypayslipEditComponent,
    SalarypayslipDetailComponent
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
  exports:[SalarypayslipRoutingModule]
})
export class SalarypayslipModule { }
