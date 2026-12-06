import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import {HttpClient, HttpClientModule, HTTP_INTERCEPTORS} from '@angular/common/http'

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

import { SharedModule } from './Shared/shared.module';

import { FormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from "@angular/platform-browser/animations";
// Import library module
import { NgxSpinnerModule } from "ngx-spinner";
import { PaginationModule } from 'ngx-bootstrap/pagination';

import { LoadingSpinnerInterceptorInterceptor } from './interceptors/loading-spinner-interceptor.interceptor';
import { CacheInterceptorInterceptor } from './interceptors/cache-interceptor.interceptor';

import { CoreModule } from 'src/Core/core.module';
import { EmployeeModule } from 'src/employee/employee.module';
import { PermissionModule } from 'src/permission/permission.module';
import { MenuModule } from 'src/menu/menu.module';

import { JobTitleModule } from 'src/job-title/job-title.module';
import { TimesheetPhaseModule } from 'src/timesheet-phase/timesheet-phase.module';
import { TimeSheetRecordModule } from 'src/time-sheet-record/time-sheet-record.module';
import { ToastrModule } from 'ngx-toastr';
import { LoadingInterceptor } from 'src/Core/Interceptors/loading.interceptor';
import { NgSelectModule } from '@ng-select/ng-select';
import { JWTInterceptor } from 'src/Core/Interceptors/jwt.interceptor';
import { ContractTypePipe } from './Shared/Pipes/contract-type.pipe';
import { ContractModule } from 'src/contract/contract.module';

// import ngx-translate and the http loader

// AoT requires an exported function for factories

@NgModule({
  declarations: [
    AppComponent,
   


  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    SharedModule,
    PermissionModule,
    MenuModule,
    JobTitleModule,
   
   
  
    
   
    

    FormsModule,
    BrowserAnimationsModule,
    NgxSpinnerModule,
    PaginationModule,
  
    NgSelectModule,
    ToastrModule.forRoot({
      positionClass: 'toast-bottom-right',
      preventDuplicates: true,
   

})
    

    

    
 
  ],
  providers: [  {provide:HTTP_INTERCEPTORS,useClass:LoadingInterceptor,multi:true},
   
    {provide:HTTP_INTERCEPTORS,useClass:JWTInterceptor,multi:true}
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
