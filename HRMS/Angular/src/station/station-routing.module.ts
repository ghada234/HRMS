import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { StationComponent } from './station/station.component';
import { StationAddComponent } from './station-add/station-add.component';
import { StationDetailComponent } from './station/station-detail/station-detail.component';
import { StationsDetailComponent } from './stations-detail/stations-detail.component';
import { StationsEditComponent } from './stations-edit/stations-edit.component';
import { PermissionAuthGuard } from 'src/app/Shared/Guards/permission-auth.guard';

const routes: Routes = [
  {
    path: '',
    component: StationComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'station', permissionType: 'View' }


  }, {
    path: "add",
    component: StationAddComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'station', permissionType: 'Insertion' }


  },

  {
    path: 'detail/:id', component: StationsDetailComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'station', permissionType: 'View' }
  },
  {
    path: 'edit/:id', component: StationsEditComponent,
    canActivate: [PermissionAuthGuard],
    data: { menuURL: 'station', permissionType: 'Edit' }
  },



]


@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    RouterModule.forChild(routes)
  ],
  exports: [RouterModule]
})
export class StationRoutingModule { }
