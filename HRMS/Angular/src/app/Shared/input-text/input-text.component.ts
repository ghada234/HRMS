import { Component, ElementRef, Input, OnInit, Self, ViewChild } from '@angular/core';
import { NgControl } from '@angular/forms';

@Component({
  selector: 'app-input-text',
  templateUrl: './input-text.component.html',
  styleUrls: ['./input-text.component.css']
})
export class InputTextComponent implements OnInit {
  @ViewChild('input',{static:true}) input:ElementRef;
  @Input() type="text";
  @Input() label:string;
  onChange(event){}
  onTouched(){}


  constructor(@Self() public controlDir:NgControl) {
    this.controlDir.valueAccessor=this;
   }

  ngOnInit(): void {
    const control =this.controlDir.control;
    const validator=control.validator?[control.validator]:[];
    //async validators use to check something in api

    control.setValidators(validator);

    //try and validate our form in inializations
    control.updateValueAndValidity()

  }
  writeValue(obj: any): void {
    this.input.nativeElement.value=obj || '';
      }
      registerOnChange(fn: any): void {
     this.onChange=fn;
      }
      registerOnTouched(fn: any): void {
      this.onTouched=fn
      }

}
