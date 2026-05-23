import { Component, effect, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { switchMap } from 'rxjs';
import { UserService } from '../../../core/services/user.service';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './user-form.component.html'
})
export class UserFormComponent {
  private readonly userService = inject(UserService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly form = inject(FormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
  });

  readonly error = signal<string | null>(null);

  private readonly user = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => this.userService.getById(params.get('id')!))
    )
  );

  constructor() {
    effect(() => {
      const user = this.user();
      if (user) this.form.patchValue(user, { emitEvent: false });
    });
  }

  invalid(field: string): boolean {
    const c = this.form.get(field);
    return !!(c?.invalid && c.touched);
  }

  submit(): void {
    if (this.form.invalid) return;
    const id = this.route.snapshot.paramMap.get('id')!;
    const { email, firstName, lastName } = this.form.getRawValue();
    this.userService.update({ id, email: email!, firstName: firstName!, lastName: lastName! }).subscribe({
      next: () => this.router.navigate(['/users']),
      error: () => this.error.set('Failed to update user.'),
    });
  }
}
