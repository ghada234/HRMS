import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ComissionComponent } from './comission/comission.component';
import { ComissionAddComponent } from './comission-add/comission-add.component';
import { ComissionEditComponent } from './comission-edit/comission-edit.component';
import { ComissionDetailComponent } from './comission-detail/comission-detail.component';
import { RouterModule } from '@angular/router';
import { HttpLoaderFactory} from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { ComissionRoutingModule } from './comission-routing.module';



@NgModule({
  declarations: [
    ComissionComponent,
    ComissionAddComponent,
    ComissionEditComponent,
    ComissionDetailComponent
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
  exports:[ComissionRoutingModule]
})
export class CommissionModule { }
