import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser'; // Import By
import { DebugElement } from '@angular/core'; // Import DebugElement

import { ProgressControlsComponent } from './progress-controls.component';
// FormsModule is already imported by ProgressControlsComponent itself as it's standalone.

describe('ProgressControlsComponent', () => {
  let component: ProgressControlsComponent;
  let fixture: ComponentFixture<ProgressControlsComponent>;
  let rangeInputDebugElement: DebugElement;
  let rectangleDebugElement: DebugElement;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProgressControlsComponent] // ProgressControlsComponent already imports FormsModule
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProgressControlsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges(); // Initial binding

    // Get debug elements after initial change detection
    rangeInputDebugElement = fixture.debugElement.query(By.css('input[type="range"]'));
    rectangleDebugElement = fixture.debugElement.query(By.css('.progress-bar'));
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should update grayValue when range input changes', async () => {
    expect(rangeInputDebugElement).toBeTruthy(); // Ensure the input element is found

    const rangeInputElement = rangeInputDebugElement.nativeElement as HTMLInputElement;
    rangeInputElement.value = '200';
    rangeInputElement.dispatchEvent(new Event('input')); // Dispatch 'input' for ngModel

    fixture.detectChanges(); // Trigger change detection for ngModel
    await fixture.whenStable(); // Wait for async ngModel updates

    expect(component.grayValue).toBe(200); // Note: ngModel usually sets it as a number if possible
  });

  it('should update grayValue as a number when range input changes', async () => {
    expect(rangeInputDebugElement).toBeTruthy();
    const rangeInputElement = rangeInputDebugElement.nativeElement as HTMLInputElement;
    
    rangeInputElement.value = '150';
    rangeInputElement.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    await fixture.whenStable();
    
    // ngModel should convert the string value from the input to a number
    // as grayValue is typed as number.
    expect(component.grayValue).toBe(150); 
    expect(typeof component.grayValue).toBe('number');
  });

  it('should update rectangle background color when grayValue changes', () => {
    expect(rectangleDebugElement).toBeTruthy(); // Ensure the rectangle element is found

    component.grayValue = 100;
    fixture.detectChanges(); // Apply the binding to the style

    const rectangleElement = rectangleDebugElement.nativeElement as HTMLElement;
    expect(rectangleElement.style.backgroundColor).toBe('rgb(100, 100, 100)');

    component.grayValue = 50;
    fixture.detectChanges();
    expect(rectangleElement.style.backgroundColor).toBe('rgb(50, 50, 50)');
  });
});
