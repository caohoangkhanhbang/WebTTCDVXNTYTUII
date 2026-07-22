import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Tintuc } from './tintuc';

describe('Tintuc', () => {
  let component: Tintuc;
  let fixture: ComponentFixture<Tintuc>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Tintuc],
    }).compileComponents();

    fixture = TestBed.createComponent(Tintuc);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
