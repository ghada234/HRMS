import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { MenuItem } from 'src/app/models/MenuItem';
import { SecurityService } from 'src/security/security.service';
import { MenuService } from '../menu.service';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.css']
})
export class MenuComponent implements OnInit {

  menuItems:MenuItem[];

  constructor(private menuservice:MenuService,private securityservice:SecurityService,private translate:TranslateService) {
    this.menuItems=this.menuservice.getmenuitems();
   }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getMenuItems();
  }
  getMenuItems(){
    return this.menuservice.getMenuItem().subscribe(res=>{
      console.log(res)
       this.menuItems=res
       this.menuservice.setmenuitems(res);

    },error=>{
      console.log(error)
    })
  }

  

}
