import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
;
import { EmployeeComplaintEditComponent } from './employee-complaint-edit/employee-complaint-edit.component';
import { EmployeeComplaintDetailComponent } from './employee-complaint-detail/employee-complaint-detail.component';
import { EmployeeComplaintComponent } from './employee-complaint/employee-complaint.component';
import { EmployeeComplaintAddComponent } from './employee-complaint-add/employee-complaint-add.component';
import { RouterModule } from '@angular/router';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { HttpLoaderFactory, SharedModule } from 'src/app/Shared/shared.module';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { EmployeeComplaintRoutingModule } from './employee-complaint-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';




@NgModule({
  declarations: [
  EmployeeComplaintComponent,
  EmployeeComplaintEditComponent,
  EmployeeComplaintDetailComponent,
  EmployeeComplaintAddComponent,
 
  ],
  imports: [
    CommonModule,RouterModule,NgxDatatableModule,SharedModule,BsDatepickerModule,NgSelectModule,ReactiveFormsModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),

  ],
  exports:[EmployeeComplaintRoutingModule]
})
export class EmployeeComplaintModule { }
