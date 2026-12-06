import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ContractComponent } from './contract/contract.component';
import { RouterModule } from '@angular/router';
import { AppRoutingModule } from 'src/app/app-routing.module';

import { ContractDetailComponent } from './contract/contract-detail/contract-detail.component';
import { ContractRoutingModule } from './contract-routing.module';
import { ContractEditComponent } from './contract-edit/contract-edit.component';
import { ContractAddComponent } from './contract-add/contract-add.component';
import { ReactiveFormsModule } from '@angular/forms';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';

import { HttpLoaderFactory } from 'src/app/Shared/shared.module';
import { SharedModule } from 'src/app/Shared/shared.module'
import { HttpClient } from '@angular/common/http';



@NgModule({
  declarations: [
    ContractComponent,
    ContractDetailComponent,
    ContractEditComponent,
    ContractAddComponent
  ],
  imports: [
    CommonModule,RouterModule,ReactiveFormsModule,SharedModule,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
  ],
  
  exports:[
  ContractRoutingModule
  ]
})
export class ContractModule { }
