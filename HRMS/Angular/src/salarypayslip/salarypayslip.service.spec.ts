import { TestBed } from '@angular/core/testing';

import { SalarypayslipService } from './salarypayslip.service';

describe('SalarypayslipService', () => {
  let service: SalarypayslipService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SalarypayslipService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
