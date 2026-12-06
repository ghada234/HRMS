import { Pipe, PipeTransform } from '@angular/core';
import { AttendanceType } from 'src/app/models/Enum/AttendanceType';

@Pipe({
  name: 'attendanceType'
})
export class AttendanceTypePipe implements PipeTransform {

  transform(value: number): any{
    const attendtypeString = AttendanceType[value];
    const translationKey = `attendanceTypes.${attendtypeString}`;
    // return this.translate.instant(translationKey);
    return translationKey;
  }

}
