import { TestBed } from '@angular/core/testing';
import { AppComponent } from './app.component';
import { ProgressControlsComponent } from './progress-controls/progress-controls.component'; // Import ProgressControlsComponent

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent, ProgressControlsComponent], // Add ProgressControlsComponent here
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  // The following tests are removed as app.component.html was changed
  // and no longer includes a title or the default h1.
  // it(`should have the 'angular-progress-bar-app' title`, () => {
  //   const fixture = TestBed.createComponent(AppComponent);
  //   const app = fixture.componentInstance;
  //   expect(app.title).toEqual('angular-progress-bar-app');
  // });

  // it('should render title', () => {
  //   const fixture = TestBed.createComponent(AppComponent);
  //   fixture.detectChanges();
  //   const compiled = fixture.nativeElement as HTMLElement;
  //   expect(compiled.querySelector('h1')?.textContent).toContain('Hello, angular-progress-bar-app');
  // });
});
