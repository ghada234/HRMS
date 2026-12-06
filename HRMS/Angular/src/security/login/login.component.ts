import { DOCUMENT } from '@angular/common';
import { AfterViewInit, Component, Inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { SecurityService } from '../security.service';
declare var $:any;
@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit,AfterViewInit {
  
loginForm:FormGroup;
  constructor(@Inject(DOCUMENT) private document: Document,private securityservice:SecurityService,private router:Router,
  private toastr:ToastrService
  ) { }
  ngOnInit(): void {
    this.createLoginForm()
  }

  ngAfterViewInit(): void {
   
    // $.getScript("../../assets/vendors/core/core.js")
    // // $.getScript("../../assets/js/data-table.js")

    // $.getScript("../../assets/js/template.js")
    // $.getScript("https://cdn.jsdelivr.xyz/npm/@popperjs/core@2.10.2/dist/umd/popper.min.js")
  }

  createLoginForm() {
    this.loginForm = new FormGroup({
      email: new FormControl('',  [
        Validators.required,
        Validators.pattern('^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$'),
      ]),
      password: new FormControl('', Validators.required),
    });

  }



 

  onsubmit(){

    this.securityservice.login(this.loginForm.value).subscribe(res=>{

      console.log("login suceesfully")
      this.toastr.success("login successfuly")
      this.router.navigateByUrl("layout/dashboard");

    },error=>{
      this.toastr.error("Not Authorized")
    })


  }



}
