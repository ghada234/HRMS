import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeTerminationComponent } from './employee-termination/employee-termination.component';
import { EmployeeTerminationAddComponent } from './employee-termination-add/employee-termination-add.component';
import { EmployeeTerminationDetailComponent } from './employee-termination-detail/employee-termination-detail.component';
import { EmployeeTerminationEditComponent } from './employee-termination-edit/employee-termination-edit.component';
import { RouterModule } from '@angular/router';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { NgSelectModule } from '@ng-select/ng-select';
import { ReactiveFormsModule } from '@angular/forms';
import { EmployeeTerminationRoutingModule } from './employee-termination-routing.module';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    EmployeeTerminationComponent,
    EmployeeTerminationAddComponent,
    EmployeeTerminationDetailComponent,
    EmployeeTerminationEditComponent
  ],
  imports: [
    CommonModule,RouterModule,NgxDatatableModule,NgSelectModule,ReactiveFormsModule,SharedModule,BsDatepickerModule,

    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[EmployeeTerminationRoutingModule]
})
export class EmployeeTerminationModule { }
