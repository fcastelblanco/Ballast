import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly form = inject(FormBuilder).group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  readonly error = signal<string | null>(null);

  invalid(field: string): boolean {
    const c = this.form.get(field);
    return !!(c?.invalid && c.touched);
  }

  submit(): void {
    if (this.form.invalid) return;
    this.error.set(null);
    const { email, password, firstName, lastName } = this.form.getRawValue();
    this.auth.register({ email: email!, password: password!, firstName: firstName!, lastName: lastName! }).subscribe({
      next: () => this.router.navigate(['/users']),
      error: (err) => this.error.set(err.status === 400 ? 'Email is already registered.' : 'Registration failed.'),
    });
  }
}
