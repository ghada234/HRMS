import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeememoComponent } from './employeememo/employeememo.component';
import { EmployeememoEditComponent } from './employeememo-edit/employeememo-edit.component';
import { EmployeememoAddComponent } from './employeememo-add/employeememo-add.component';
import { EmployeememoDetailComponent } from './employeememo-detail/employeememo-detail.component';
import { RouterModule } from '@angular/router';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { HttpLoaderFactory, SharedModule } from 'src/app/Shared/shared.module';
import { EmployeememoRoutingModule } from './employeememo-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    EmployeememoComponent,
    EmployeememoEditComponent,
    EmployeememoAddComponent,
    EmployeememoDetailComponent
  ],
  imports: [
    CommonModule,RouterModule,NgxDatatableModule,SharedModule,ReactiveFormsModule,BsDatepickerModule,NgSelectModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[EmployeememoRoutingModule]
})
export class EmployeeMemoModule { }
