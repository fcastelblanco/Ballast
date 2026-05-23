import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { UpdateUserRequest, UserDto } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);

  getAll() {
    return this.http.get<UserDto[]>('/users');
  }

  getById(id: string) {
    return this.http.get<UserDto>(`/users/${id}`);
  }

  update(req: UpdateUserRequest) {
    return this.http.put<UserDto>(`/users/${req.id}`, req);
  }

  delete(id: string) {
    return this.http.delete<void>(`/users/${id}`);
  }
}
