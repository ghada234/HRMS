import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PermissionComponent } from './permission/permission.component';
import { RouterModule } from '@angular/router';
import { PermissionRoutingModule } from './permission-routing.module';
import { PermissionDetailComponent } from './permission-detail/permission-detail.component';
import { PemissionEditComponent } from './pemission-edit/pemission-edit.component';
import { PermissionAddComponent } from './permission-add/permission-add.component';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { ReactiveFormsModule } from '@angular/forms'
import { NgxDatatableModule } from '@swimlane/ngx-datatable';

import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';





@NgModule({
  declarations: [
    PermissionComponent,
    PermissionDetailComponent,
    PemissionEditComponent,
    PermissionAddComponent,
  ],
  imports: [
    CommonModule,SharedModule,ReactiveFormsModule,RouterModule,NgxDatatableModule, TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),

  ],
  exports:[
    PermissionRoutingModule,PermissionComponent
  ]
})
export class PermissionModule { }
