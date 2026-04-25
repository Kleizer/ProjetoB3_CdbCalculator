import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CdbService } from '../services/cdb'; // Ajuste o caminho se necessário
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-cdb-calculator',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './cdb-calculator.html',
  styleUrls: ['./cdb-calculator.css']
})
export class CdbCalculatorComponent {
  form: FormGroup;
  resultado: any = null;

  constructor(private fb: FormBuilder, private cdbService: CdbService, private cdr: ChangeDetectorRef) {
    this.form = this.fb.group({
      initialValue: [null, [Validators.required, Validators.min(0.01)]],
      months: [null, [Validators.required, Validators.min(2)]]
    });
  }

  calcular() {
    // 1. Força o formulário a pegar o valor atual do campo de texto, 
    // mesmo que o evento 'change' ainda não tenha disparado totalmente.
    this.form.get('initialValue')?.updateValueAndValidity();
    this.form.get('months')?.updateValueAndValidity();

    if (this.form.valid) {
      const { initialValue, months } = this.form.value;

      this.cdbService.calcular(initialValue, months).subscribe({
        next: (res) => {
          this.resultado = res;
          this.cdr.detectChanges(); // Força a tela a atualizar com o resultado
        },
        error: (err) => console.error('Erro:', err)
      });
    }
  }
}
