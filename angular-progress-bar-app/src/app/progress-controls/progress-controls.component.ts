import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms'; // Import FormsModule

@Component({
  selector: 'app-progress-controls',
  imports: [FormsModule], // Add FormsModule here
  templateUrl: './progress-controls.component.html',
  styleUrl: './progress-controls.component.css'
})
export class ProgressControlsComponent {
  public grayValue: number = 128; // Declare and initialize grayValue
}
