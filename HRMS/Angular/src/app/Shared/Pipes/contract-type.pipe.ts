import { Pipe, PipeTransform } from '@angular/core';
import { ContractType } from 'src/app/models/Enum/ContarctType';

@Pipe({
  name: 'contractType'
})
export class ContractTypePipe implements PipeTransform {

  transform(value: number): any{
    const contarcttypeString = ContractType[value];
    const translationKey = `contractTypes.${contarcttypeString}`;
    // return this.translate.instant(translationKey);
    return translationKey;
  }


}
