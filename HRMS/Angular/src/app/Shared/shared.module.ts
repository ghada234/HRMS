import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableViewComponent } from './table-view/table-view.component';
import { InputTextComponent } from './input-text/input-text.component';
import { ConfirmationDialougeComponent } from './ConfirmationDialouge/confirmation-dialouge/confirmation-dialouge.component';
import {TranslateLoader, TranslateModule} from '@ngx-translate/core';



import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { HttpClient } from '@angular/common/http';
import { IsGrantedDirective } from 'src/Core/Directives/is-granted.directive';
import { PermissionAuthGuard } from './Guards/permission-auth.guard';
import { SigninstatusPipe } from './Pipes/signinstatus.pipe';
import { SignoutstatusPipe } from './Pipes/signoutstatus.pipe';
import { ExitTypePipe } from './Pipes/exit-type.pipe';
import { ContractTypePipe } from './Pipes/contract-type.pipe';
import { BadgeTypePipe } from './Pipes/badge-type.pipe';
import { AttendanceTypePipe } from './Pipes/attendance-type.pipe';
import { CurrencyTypePipe } from './Pipes/currency-type.pipe';
import { HrModulePipe } from './Pipes/hr-module.pipe';
import { PayslipforsalaryComponent } from './payslipforsalary/payslipforsalary.component';





export function HttpLoaderFactory(http: HttpClient) {
  return new TranslateHttpLoader(http);
}


@NgModule({
  declarations: [
    TableViewComponent,
    InputTextComponent,
    ConfirmationDialougeComponent,
    IsGrantedDirective,
    ContractTypePipe,
    BadgeTypePipe,
    AttendanceTypePipe,
    CurrencyTypePipe,
    HrModulePipe,
    PayslipforsalaryComponent

   
  
    
  ],
  imports: [
    CommonModule,TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
    
    

  ],
  exports:[
    TableViewComponent,InputTextComponent,IsGrantedDirective,TranslateModule,ContractTypePipe,BadgeTypePipe,AttendanceTypePipe,CurrencyTypePipe,HrModulePipe
    ,PayslipforsalaryComponent

  ],
  providers: [PermissionAuthGuard],
})
export class SharedModule { }
