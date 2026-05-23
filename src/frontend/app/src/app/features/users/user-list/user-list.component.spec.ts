import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { UserListComponent } from './user-list.component';
import { UserService } from '../../../core/services/user.service';
import { UserDto } from '../../../core/models/user.model';

const mockUsers: UserDto[] = [
  { id: '1', email: 'alice@example.com', firstName: 'Alice', lastName: 'Smith', createdAt: '2026-01-01T00:00:00Z' },
  { id: '2', email: 'bob@example.com', firstName: 'Bob', lastName: 'Jones', createdAt: '2026-01-02T00:00:00Z' },
];

describe('UserListComponent', () => {
  let userServiceSpy: jasmine.SpyObj<UserService>;

  beforeEach(async () => {
    userServiceSpy = jasmine.createSpyObj('UserService', ['getAll', 'delete']);
    userServiceSpy.getAll.and.returnValue(of(mockUsers));

    await TestBed.configureTestingModule({
      imports: [UserListComponent],
      providers: [
        { provide: UserService, useValue: userServiceSpy },
        provideRouter([]),
      ],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(UserListComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should load users on init', () => {
    const fixture = TestBed.createComponent(UserListComponent);
    fixture.detectChanges();
    expect(fixture.componentInstance.users()).toEqual(mockUsers);
  });

  it('should have null confirmingId initially', () => {
    const fixture = TestBed.createComponent(UserListComponent);
    expect(fixture.componentInstance.confirmingId()).toBeNull();
  });

  it('deleteConfirmed() should call delete and reload', () => {
    userServiceSpy.delete.and.returnValue(of(undefined));
    const fixture = TestBed.createComponent(UserListComponent);
    fixture.detectChanges();
    fixture.componentInstance.deleteConfirmed('1');
    fixture.detectChanges();
    expect(userServiceSpy.delete).toHaveBeenCalledWith('1');
    expect(userServiceSpy.getAll).toHaveBeenCalledTimes(2);
  });

  it('deleteConfirmed() should clear confirmingId before calling delete', () => {
    userServiceSpy.delete.and.returnValue(of(undefined));
    const fixture = TestBed.createComponent(UserListComponent);
    fixture.detectChanges();
    fixture.componentInstance.confirmingId.set('1');
    fixture.componentInstance.deleteConfirmed('1');
    expect(fixture.componentInstance.confirmingId()).toBeNull();
  });

  it('should set error signal when delete fails', () => {
    userServiceSpy.delete.and.returnValue(throwError(() => new Error('fail')));
    const fixture = TestBed.createComponent(UserListComponent);
    fixture.detectChanges();
    fixture.componentInstance.deleteConfirmed('1');
    expect(fixture.componentInstance.error()).toBe('Failed to delete user.');
  });
});
