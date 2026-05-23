import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { switchMap } from 'rxjs';
import { UserDto } from '../../../core/models/user.model';
import { UserService } from '../../../core/services/user.service';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './user-list.component.html'
})
export class UserListComponent {
  private readonly userService = inject(UserService);

  private readonly reload = signal(0);
  readonly users = toSignal(
    toObservable(this.reload).pipe(switchMap(() => this.userService.getAll())),
    { initialValue: [] as UserDto[] }
  );

  readonly confirmingId = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  deleteConfirmed(id: string): void {
    this.confirmingId.set(null);
    this.userService.delete(id).subscribe({
      next: () => this.reload.update(v => v + 1),
      error: () => this.error.set('Failed to delete user.'),
    });
  }
}
