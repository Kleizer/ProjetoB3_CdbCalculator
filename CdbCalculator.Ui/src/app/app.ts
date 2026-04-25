import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CdbCalculatorComponent } from './cdb-calculator/cdb-calculator';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CdbCalculatorComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('CdbCalculator.Ui');
}
