import { Pipe, PipeTransform } from '@angular/core';
import { BadgeType } from 'src/app/models/Enum/BadgeType';

@Pipe({
  name: 'badgeType'
})
export class BadgeTypePipe implements PipeTransform {

  transform(value: number): any{
    const badgetypeString = BadgeType[value];
    const translationKey = `badgesTypes.${badgetypeString}`;
    // return this.translate.instant(translationKey);
    return translationKey;
  }
}
