import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EmployeeOfTheMonthAddComponent } from './employee-of-the-month-add.component';

describe('EmployeeOfTheMonthAddComponent', () => {
  let component: EmployeeOfTheMonthAddComponent;
  let fixture: ComponentFixture<EmployeeOfTheMonthAddComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EmployeeOfTheMonthAddComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EmployeeOfTheMonthAddComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
