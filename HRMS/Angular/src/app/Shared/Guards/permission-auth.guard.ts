import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Observable } from 'rxjs';
import { PermissionManagerService } from '../../../Core/Services/permission-manager.service';

@Injectable({
  providedIn: 'root'
})
export class PermissionAuthGuard implements CanActivate {

  constructor(private permissionnmanagers:PermissionManagerService,private toastr:ToastrService,private router:Router){

  }
  canActivate(
    next: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {

      console.log("guard work")
      const menuURL = next.data['menuURL']; 
      const requiredPermissionType = next.data['permissionType'];
  

    const hasPermission = this.permissionnmanagers.isGranted(menuURL, requiredPermissionType);
    if(hasPermission){
      return true;
    }
    this.toastr.error("You Are Not Allowed")
    this.router.navigateByUrl("/unauthorized")
    

    return false;

  }
  
}
