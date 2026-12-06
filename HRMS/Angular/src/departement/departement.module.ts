import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DepartementComponent } from './departement/departement.component';
import { DepartementDetailComponent } from './departement-detail/departement-detail.component';
import { DepartementAddComponent } from './departement-add/departement-add.component';
import { RouterModule } from '@angular/router';
import { DepartementRoutingModule } from './departement-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory, SharedModule } from 'src/app/Shared/shared.module';
import { DepartmentEditComponent } from './department-edit/department-edit.component';

import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';




@NgModule({
  declarations: [
    DepartementComponent,
    DepartementDetailComponent,
    DepartementAddComponent,
    DepartmentEditComponent
  ],
  imports: [
    CommonModule,RouterModule,ReactiveFormsModule,SharedModule, NgxDatatableModule,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[DepartementRoutingModule]
})
export class DepartementModule { }
