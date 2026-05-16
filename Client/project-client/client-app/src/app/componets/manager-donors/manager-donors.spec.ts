import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManagerDonors } from './manager-donors';

describe('ManagerDonors', () => {
  let component: ManagerDonors;
  let fixture: ComponentFixture<ManagerDonors>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ManagerDonors]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ManagerDonors);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
