import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { MenuItem } from 'src/app/models/MenuItem';
import { SecurityService } from 'src/security/security.service';
import { MenuService } from '../menu.service';

@Component({
  selector: 'app-edit-menu',
  templateUrl: './edit-menu.component.html',
  styleUrls: ['./edit-menu.component.css']
})
export class EditMenuComponent implements OnInit {
  EditMenuForm:FormGroup;
  menu:MenuItem;
  constructor(private menuservice:MenuService,private route:ActivatedRoute,private router:Router,private securityservice:SecurityService,private translate:TranslateService) { }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.createeditMenuForm()
    this.getMenuById()
  }

  createeditMenuForm() {
    this.EditMenuForm= new FormGroup({
      title: new FormControl('', Validators.required),
      navigateURL: new FormControl('', Validators.required),
      
    });
  }
  getMenuById(){

    this.menuservice.getMenuItemBy(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.menu=res;
        //intialize form
        this.initalizeMenuForm();

      }
    },error=>{
      console.log(error);
    })

    
  }

  
  initalizeMenuForm(){
    this.EditMenuForm.get('title').reset(this.menu.title);
    this.EditMenuForm.get('navigateURL').reset(this.menu.navigateURL);
 
  }

  onsubmit(){
    this.menuservice.EditMenuItem(+this.route.snapshot.paramMap.get("id"),this.EditMenuForm.value).subscribe(res=>{
      if(res){
              this.router.navigateByUrl("layout/menu")
      }
    })
  }



}
