import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Permssion } from 'src/app/models/Permission';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { SecurityService } from 'src/security/security.service';
import { PermissionService } from '../permission.service';

@Component({
  selector: 'app-permission',
  templateUrl: './permission.component.html',
  styleUrls: ['./permission.component.css']
})
export class PermissionComponent implements OnInit {

  permission:Permssion[];

  constructor(private permissionservice:PermissionService,private router:Router,private toastr:ToastrService
    ,private securityservice:SecurityService,private translate:TranslateService
    ,private confirmationdialouge:ConfirmationDialougeService
    ) { 
      this.permission=this.permissionservice.getpermission()
    }

  ngOnInit(): void {

    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
this.getPermission();

    
  }

getPermission(){
  this.permissionservice.getPermission().subscribe(res=>{
    if(res){
      console.log(res);
      
      // this.permission=res;
      this.permissionservice.setpermission(res);
      this.permission=this.permissionservice.getpermission()
    }
  },error=>{
    console.log(error);
  })
}


openConfirmationDialog(id: number) {
  this.confirmationdialouge
    .confirm('Confirm please' ,'Do you want to delete jobtitle')
    .then((confirmed) => {
      this.permissionservice.deletepermission(id).subscribe(
        (res) => {

          this.toastr.success("permission deleted suceesfuly")
          console.log(res);
      
          // this.employees = this.employees.filter((x) => x.i !== productid);
        
        },
        (error) => {
          this.toastr.error("Can not delete permission")
        }
      );
    })
    .catch(() =>
      console.log(
        'User dismissed the dialog (e.g., by using ESC, clicking the cross icon, or clicking outside the dialog)'
      )
    );
}


}
