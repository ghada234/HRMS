import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { MenuComponent } from './menu/menu.component';
import { AddMenuComponent } from './add-menu/add-menu.component';
import { EditMenuComponent } from './edit-menu/edit-menu.component';

const routes: Routes = [
  {
    path: '',
    component: MenuComponent,
    

  }
  ,{
    path:"add",
    component:AddMenuComponent

  }
  ,{
    path:"edit/:id",
    component:EditMenuComponent

  }
]

@NgModule({
  declarations: [],
  imports: [
    CommonModule,RouterModule.forChild(routes)
  ],
  exports:[
    RouterModule
  ]

})
export class MenuRoutingModule { }
