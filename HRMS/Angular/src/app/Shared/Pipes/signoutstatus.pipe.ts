import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'signoutstatus'
})
export class SignoutstatusPipe implements PipeTransform {

  transform(value: number): string {
    switch (value) {
        case 1:
            return 'Regular';
        case 2:
            return 'Casual';
        case 3:
            return 'Meeting';
            default:
              return 'Unknown';

     
      
    }
}
}
