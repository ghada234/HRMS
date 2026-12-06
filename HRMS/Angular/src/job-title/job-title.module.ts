import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { JobTitleComponent } from './job-title/job-title.component';
import { JobTitleDetailComponent } from './job-title-detail/job-title-detail.component';
import { RouterModule } from '@angular/router';
import { JobTitleRoutingModule } from './job-title-routing.module';
import { JobtitleAddComponent } from './jobtitle-add/jobtitle-add.component';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { ReactiveFormsModule } from '@angular/forms';
import { JobTitleEditComponent } from './job-title-edit/job-title-edit.component';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    JobTitleComponent,
    JobTitleDetailComponent,
    JobtitleAddComponent,
    JobTitleEditComponent
  ],
  imports: [
    CommonModule,RouterModule,SharedModule,ReactiveFormsModule,NgxDatatableModule,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],exports:[
    JobTitleRoutingModule
  ]

})
export class JobTitleModule { }
