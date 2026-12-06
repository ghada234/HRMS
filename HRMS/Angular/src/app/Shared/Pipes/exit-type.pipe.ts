import { Pipe, PipeTransform } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ExitType } from 'src/app/models/Enum/ExitType';


@Pipe({
  name: 'exitType'
})
export class ExitTypePipe implements PipeTransform {
  constructor(private translate:TranslateService){}

  transform(value: number): any{
    const exitTypeString = ExitType[value];
    const translationKey = `exitTypes.${exitTypeString}`;
    // return this.translate.instant(translationKey);
    return translationKey;
  }

}
