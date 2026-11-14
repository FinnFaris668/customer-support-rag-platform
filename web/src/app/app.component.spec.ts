import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should default requester email for Workday linking demos', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance.email).toContain('@');
  });

  it('should map numeric ticket statuses to labels', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    expect(app.statusLabel(1)).toBe('WaitingPayment');
    expect(app.statusLabel('Resolved')).toBe('Resolved');
  });
});
