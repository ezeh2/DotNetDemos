import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ProgressControlsComponent } from './progress-controls/progress-controls.component'; // Import ProgressControlsComponent

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ProgressControlsComponent], // Add ProgressControlsComponent here
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  // title property is no longer used as app.component.html was overwritten.
}
