import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoginComponent } from './login/login.component';
import { RouterModule, Routes } from '@angular/router';
import { SecurityRoutingModule } from './security-routing.module';
import { SharedModule } from 'src/app/Shared/shared.module';
import { ReactiveFormsModule } from '@angular/forms';



@NgModule({
  declarations: [
    LoginComponent
  ],
  imports: [
    CommonModule,RouterModule,SharedModule,ReactiveFormsModule
  ],
  exports:[
    SecurityRoutingModule
  ]
})
export class SecurityModule { }
