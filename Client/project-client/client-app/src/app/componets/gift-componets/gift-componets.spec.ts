import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GiftComponets } from './gift-componets';

describe('GiftComponets', () => {
  let component: GiftComponets;
  let fixture: ComponentFixture<GiftComponets>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GiftComponets]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GiftComponets);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
