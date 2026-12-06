import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StationComponent } from './station/station.component';
import { StationAddComponent } from './station-add/station-add.component';
import { RouterModule } from '@angular/router';
import { StationRoutingModule } from './station-routing.module';
import { StationDetailComponent } from './station/station-detail/station-detail.component';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory, SharedModule } from 'src/app/Shared/shared.module';
import { StationsDetailComponent } from './stations-detail/stations-detail.component';
import { StationsEditComponent } from './stations-edit/stations-edit.component';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    StationComponent,
    StationAddComponent,
    StationDetailComponent,
    StationsDetailComponent,
    StationsEditComponent
  ],
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    SharedModule,
    NgxDatatableModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  exports:[
    StationRoutingModule
  ]
})
export class StationModule { }
