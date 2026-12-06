import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EmployeeExitComponent } from './employee-exit/employee-exit.component';
import { EmployeeExitAddComponent } from './employee-exit-add/employee-exit-add.component';
import { EmployeeExitDetailComponent } from './employee-exit-detail/employee-exit-detail.component';
import { EmployeeExitEditComponent } from './employee-exit-edit/employee-exit-edit.component';
import { RouterModule } from '@angular/router';
import { EmployeeExitRoutingModule } from './employee-exit-routing.module';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerAbstractComponent } from 'ngx-bootstrap/datepicker/base/bs-datepicker-container';
import { BsDatepickerInputDirective, BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { ExitTypePipe } from 'src/app/Shared/Pipes/exit-type.pipe';



@NgModule({
  declarations: [
    EmployeeExitComponent,
    EmployeeExitAddComponent,
    EmployeeExitDetailComponent,
    EmployeeExitEditComponent,
    ExitTypePipe,
  ],
  imports: [
    CommonModule,RouterModule,SharedModule,NgxDatatableModule,ReactiveFormsModule,BsDatepickerModule,NgSelectModule

    ,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[EmployeeExitRoutingModule]
})
export class EmployeeExitModule { }
