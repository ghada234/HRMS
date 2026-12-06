import { Pipe, PipeTransform } from '@angular/core';
import { HrModule } from 'src/app/models/Enum/HrModule';

@Pipe({
  name: 'hrModule'
})
export class HrModulePipe implements PipeTransform {

  transform(value: number): any{
    const hrmoduleString = HrModule[value];
    const translationKey = `hrModule.${hrmoduleString}`;
    // return this.translate.instant(translationKey);
    return translationKey;
  }

}
