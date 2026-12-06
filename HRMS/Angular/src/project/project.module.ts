import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProjectComponent } from './project/project.component';
import { ProjectDetailComponent } from './project-detail/project-detail.component';
import { RouterModule } from '@angular/router';
import { ProjectRoutingModule } from './project-routing.module';
import { ProjectAddComponent } from './project-add/project-add.component';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { ProjectEditComponent } from './project-edit/project-edit.component';
import { NgSelectModule } from '@ng-select/ng-select';




@NgModule({
  declarations: [
    ProjectComponent,
    ProjectDetailComponent,
    ProjectAddComponent,
    ProjectEditComponent,
   
  ],
  imports: [
    CommonModule,RouterModule,ReactiveFormsModule,SharedModule,NgSelectModule,NgxDatatableModule,BsDatepickerModule,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],exports:[
    ProjectRoutingModule
  ]
})
export class ProjectModule { }
