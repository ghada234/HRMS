import { Pipe, PipeTransform } from '@angular/core';
@Pipe({
    name: 'maritalStatus'
})
export class MaritalStatusPipe implements PipeTransform {
    transform(value: number): string {
        switch (value) {
            case 1:
                return 'Single';
            case 2:
                return 'Married';
            case 3:
                return 'Divorced';

            case 4:
                return 'Seperated';

            case 5:
                return ' In_A_Relationship';

            case 6:
                return 'Engaged';

            default:
                return 'Unknown';
        }
    }
}
