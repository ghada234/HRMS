import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoanComponent } from './loan/loan.component';
import { LoanAddComponent } from './loan-add/loan-add.component';
import { LoanEditComponent } from './loan-edit/loan-edit.component';
import { LoanDetailComponent } from './loan-detail/loan-detail.component';
import { RouterModule } from '@angular/router';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { LoanRoutingModule } from './loan-routing.module';



@NgModule({
  declarations: [
    LoanComponent,
    LoanAddComponent,
    LoanEditComponent,
    LoanDetailComponent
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
  exports:[LoanRoutingModule]
})
export class LoanModule { }
