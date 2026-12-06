import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeebadgeAddComponent } from './employeebadge-add/employeebadge-add.component';
import { EmployeebadgeeditComponent } from './employeebadgeedit/employeebadgeedit.component';
import { EmployeebadgeedetailComponent } from './employeebadgeedetail/employeebadgeedetail.component';
import { RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { FileUploadModule } from 'ng2-file-upload';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { EmployeebadgeRoutingModule } from './employeebadge-routing.module';
import { NgSelectModule } from '@ng-select/ng-select';





@NgModule({
  declarations: [
    EmployeebadgeAddComponent,
    EmployeebadgeeditComponent,
    EmployeebadgeedetailComponent
  ],
  imports: [
    CommonModule,RouterModule,ReactiveFormsModule,SharedModule,BsDatepickerModule,FileUploadModule ,NgxDatatableModule,BsDropdownModule.forRoot(),
    NgSelectModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),



  ],
  exports:[EmployeebadgeRoutingModule]
})
export class EmployeeBadgeModule { }
