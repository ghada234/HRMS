import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LayoutComponent } from './Components/layout/layout.component';
import { RouterModule } from '@angular/router';
// import ngx-translate and the http loader
import {TranslateLoader, TranslateModule} from '@ngx-translate/core';

import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { HttpClient } from '@angular/common/http';
import { HttpLoaderFactory, SharedModule } from 'src/app/Shared/shared.module';
import { UnauthorizedComponent } from './Components/unauthorized/unauthorized.component';





@NgModule({
  declarations: [
    LayoutComponent,
    UnauthorizedComponent,

  ],
  imports: [
    CommonModule,
    RouterModule,
    SharedModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
   

  ],

  

})
export class CoreModule { }
