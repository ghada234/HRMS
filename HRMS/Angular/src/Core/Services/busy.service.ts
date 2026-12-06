import { Injectable } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';

@Injectable({
  providedIn: 'root'
})
export class BusyService {
  busyRequestCount:number=0;

  constructor(private ngxspinner: NgxSpinnerService) { 

  }

  busySpinner(){

    this.busyRequestCount ++;
    this.ngxspinner.show();
  }

  idleSpinner(){
    this.busyRequestCount--;
    if(this.busyRequestCount<=0){
      this.busyRequestCount=0;
      this.ngxspinner.hide();
    }

  }
}
