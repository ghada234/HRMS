import { TestBed } from '@angular/core/testing';

import { EmployeememoService } from './employeememo.service';

describe('EmployeememoService', () => {
  let service: EmployeememoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EmployeememoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
