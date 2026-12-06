import { Injectable } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { ConfirmationDialougeComponent } from './confirmation-dialouge/confirmation-dialouge.component';

@Injectable({
  providedIn: 'root'
})
export class ConfirmationDialougeService {

  constructor(private modalservice:NgbModal) { }

  public confirm(
    title: string,
    message: string,
    btnOkText: string = 'OK',
    btnCancelText: string = 'Cancel',
    dialogSize: 'sm'|'lg' = 'sm'): Promise<boolean> 
    {
    const modalRef = this.modalservice.open(ConfirmationDialougeComponent, { size: dialogSize });
    modalRef.componentInstance.title = title;
    modalRef.componentInstance.message = message;
    modalRef.componentInstance.btnOkText = btnOkText;
    modalRef.componentInstance.btnCancelText = btnCancelText;
  
    return modalRef.result;
  }
}
