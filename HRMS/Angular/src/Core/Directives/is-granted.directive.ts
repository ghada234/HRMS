import { Directive, Input, TemplateRef, ViewContainerRef } from '@angular/core';
import { SecurityService } from 'src/security/security.service';
import { PermissionManagerService } from '../Services/permission-manager.service';

@Directive({
  selector: '[appIsGranted]'
})
export class IsGrantedDirective {

  constructor( private templateRef: TemplateRef<any>,
    private viewContainer: ViewContainerRef,
    private securityService:SecurityService,private permissionmanagers:PermissionManagerService) { }


    @Input() set appIsGranted(permissionParams: { menuURL: string, permissionType: string }) {
      this.isGranted(permissionParams.menuURL, permissionParams.permissionType);
    }

    private isGranted(permission: string,permissionType: string) {
      if (this.permissionmanagers.isGranted(permission,permissionType)) {
        this.viewContainer.createEmbeddedView(this.templateRef);
      } else {
        this.viewContainer.clear();
      }
    }
      
}
