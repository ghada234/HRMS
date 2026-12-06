import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeWarningComponent } from './employee-warning/employee-warning.component';
import { EmployeeWarningAddComponent } from './employee-warning-add/employee-warning-add.component';
import { EmployeeWarningEditComponent } from './employee-warning-edit/employee-warning-edit.component';
import { EmployeeWarningDetailComponent } from './employee-warning-detail/employee-warning-detail.component';
import { RouterModule } from '@angular/router';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { NgSelectModule } from '@ng-select/ng-select';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { EmployeeWarningRoutingModule } from './employee-warning-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    EmployeeWarningComponent,
    EmployeeWarningAddComponent,
    EmployeeWarningEditComponent,
    EmployeeWarningDetailComponent
  ],
  imports: [
    CommonModule,RouterModule,NgxDatatableModule,NgSelectModule,SharedModule,ReactiveFormsModule,BsDatepickerModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[EmployeeWarningRoutingModule]
})
export class EmployeeWarningModule { }
