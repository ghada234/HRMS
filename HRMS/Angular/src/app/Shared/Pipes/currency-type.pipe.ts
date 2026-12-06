import { Pipe, PipeTransform } from '@angular/core';
import { CurrencyType } from 'src/app/models/Enum/CurrenyType';

@Pipe({
  name: 'currencyType'
})
export class CurrencyTypePipe implements PipeTransform {

  transform(value: number): any{
    const badgetypeString = CurrencyType[value];
    const translationKey = `currencyTypes.${badgetypeString}`;
    // return this.translate.instant(translationKey);
    return translationKey;
  }
}
