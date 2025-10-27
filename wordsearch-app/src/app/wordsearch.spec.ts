import { TestBed } from '@angular/core/testing';

import { Wordsearch } from './wordsearch';

describe('Wordsearch', () => {
  let service: Wordsearch;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Wordsearch);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
