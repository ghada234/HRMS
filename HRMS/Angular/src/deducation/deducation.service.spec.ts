import { TestBed } from '@angular/core/testing';

import { DeducationService } from './deducation.service';

describe('DeducationService', () => {
  let service: DeducationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DeducationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
