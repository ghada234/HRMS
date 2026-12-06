import { Injectable } from '@angular/core';
import { PermissionDecoded } from 'src/app/models/UserDecoded';
import { SecurityService } from 'src/security/security.service';

@Injectable({
  providedIn: 'root'
})
export class PermissionManagerService {


  permissions: PermissionDecoded[]
  constructor(private securityservice: SecurityService) { }


  isGranted(menuURL: string, permissionType: string): boolean {
 
    let hasPermission = false;

    this.securityservice.curentUser$.subscribe(res => {
      if (res) {
        this.permissions = res.permissionObject;
  
        const permission = this.permissions.find(p => p.MenuURL === menuURL);
  
        if (permission) {
          hasPermission = permission[permissionType];
        }
        else{hasPermission=true;}
      }

    });
  
    return hasPermission;

}
}
