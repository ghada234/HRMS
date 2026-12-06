import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DeducationComponent } from './deducation/deducation.component';
import { DeducationAddComponent } from './deducation-add/deducation-add.component';
import { DeducationDetailComponent } from './deducation-detail/deducation-detail.component';
import { DeducationEditComponent } from './deducation-edit/deducation-edit.component';
import { RouterModule } from '@angular/router';
import { HttpLoaderFactory} from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { ReactiveFormsModule } from '@angular/forms';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgSelectModule } from '@ng-select/ng-select';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { DeducationRoutingModule } from './deducation-routing.module';



@NgModule({
  declarations: [
    DeducationComponent,
    DeducationAddComponent,
    DeducationDetailComponent,
    DeducationEditComponent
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
  exports:[DeducationRoutingModule]
})
export class DeducationModule { }
