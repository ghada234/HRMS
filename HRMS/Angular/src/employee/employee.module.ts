import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeComponent } from './employee/employee.component';
import { RouterModule } from '@angular/router';
import { EmployeeRoutingModule } from './employee-routing.module';
import { EmployeeDetailComponent } from './employee-detail/employee-detail.component';
import { EmployeeAddComponent } from './employee-add/employee-add.component';
import { ReactiveFormsModule } from '@angular/forms'
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { GenderPipe } from 'src/app/Shared/Pipes/gender.pipe';
import { MaritalStatusPipe } from 'src/app/Shared/Pipes/matrialstatus.pipe';
import { EmployeeEditComponent } from './employee-edit/employee-edit.component';
import { FileUploadModule } from 'ng2-file-upload';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';


import { BsDropdownModule } from 'ngx-bootstrap/dropdown';

import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { NgSelectModule } from '@ng-select/ng-select';




@NgModule({
  declarations: [
    EmployeeComponent,
    EmployeeDetailComponent,
    EmployeeAddComponent,
    GenderPipe,
    MaritalStatusPipe,
    EmployeeEditComponent,

 
  ],
  imports: [
    CommonModule,RouterModule,ReactiveFormsModule,NgSelectModule,BsDatepickerModule,SharedModule,FileUploadModule ,NgxDatatableModule,BsDropdownModule.forRoot(),

    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),


  ],
  exports:[
    EmployeeRoutingModule,EmployeeComponent
  ]
})
export class EmployeeModule { }
