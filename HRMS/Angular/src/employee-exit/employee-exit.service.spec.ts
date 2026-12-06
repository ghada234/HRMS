import { TestBed } from '@angular/core/testing';

import { EmployeeExitService } from './employee-exit.service';

describe('EmployeeExitService', () => {
  let service: EmployeeExitService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EmployeeExitService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
