import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MenuComponent } from './menu/menu.component';
import { MenuRoutingModule } from './menu-routing.module';
import { AddMenuComponent } from './add-menu/add-menu.component';
import { RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { EditMenuComponent } from './edit-menu/edit-menu.component';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    MenuComponent,
    AddMenuComponent,
    EditMenuComponent
  ],
  imports: [
    CommonModule,RouterModule,
    ReactiveFormsModule,SharedModule,NgxDatatableModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],exports:[
    MenuRoutingModule
  ]
})
export class MenuModule { }
