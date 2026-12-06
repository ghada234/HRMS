import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { SecurityService } from 'src/security/security.service';
import { MenuService } from '../menu.service';

@Component({
  selector: 'app-add-menu',
  templateUrl: './add-menu.component.html',
  styleUrls: ['./add-menu.component.css']
})
export class AddMenuComponent implements OnInit {
AddMenuForm:FormGroup;

  constructor(private menuservice:MenuService,private router:Router,private toastr:ToastrService,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {

    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.createAddMenuForm();

  }
  onsubmit(){
    this.menuservice.AddMenuItem(this.AddMenuForm.value).subscribe(res=>{
      if(res){
        var menuItems=this.menuservice.getmenuitems();
        menuItems.push(res);
        this.menuservice.setmenuitems(menuItems)
        this.toastr.success("menu item Added Suceesfuly");

        this.router.navigateByUrl("layout/menu");

      }
    })

  }

  createAddMenuForm() {
    this.AddMenuForm= new FormGroup({
      title: new FormControl('', Validators.required),
      navigateURL: new FormControl('', Validators.required),
      
    });
  }


}
