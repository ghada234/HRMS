import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';
import { BonusComponent } from './bonus/bonus.component';
import { BonusAddComponent } from './bonus-add/bonus-add.component';
import { BonusDetailComponent } from './bonus-detail/bonus-detail.component';
import { BonusEditComponent } from './bonus-edit/bonus-edit.component';

const routes: Routes = [
  {
    path: '',
    component: BonusComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'bonus', permissionType: 'View' }


  }, {
    path: "add",
    component: BonusAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'bonus', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: BonusDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'bonus', permissionType: 'View' }
  },

  {
    path: 'edit/:id', component: BonusEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'bonus', permissionType: 'Edit' }
  },

]

@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[RouterModule]
})
export class BonusRoutingModule { }
