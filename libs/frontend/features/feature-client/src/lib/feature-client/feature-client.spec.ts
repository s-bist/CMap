import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FeatureClient } from './feature-client';

describe('FeatureClient', () => {
  let component: FeatureClient;
  let fixture: ComponentFixture<FeatureClient>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FeatureClient],
    }).compileComponents();

    fixture = TestBed.createComponent(FeatureClient);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
