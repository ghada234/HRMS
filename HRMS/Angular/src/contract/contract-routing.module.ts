import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';


import { ContractComponent } from './contract/contract.component';
import { ContractDetailComponent } from './contract/contract-detail/contract-detail.component';
import { ContractAddComponent } from './contract-add/contract-add.component';
import { ContractEditComponent } from './contract-edit/contract-edit.component';

const routes: Routes = [
  {
    path: '',
    component: ContractComponent,



  },

  {
    path: 'add',
    component: ContractAddComponent,



  },

  { path: 'detail/:id', component: ContractDetailComponent },

  { path: 'edit/:id', component: ContractEditComponent },

]
@NgModule({
  declarations: [],
  imports: [
    CommonModule, RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class ContractRoutingModule { }
