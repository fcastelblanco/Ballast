import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { UserFormComponent } from './user-form.component';
import { UserService } from '../../../core/services/user.service';
import { UserDto } from '../../../core/models/user.model';

const mockUser: UserDto = {
  id: 'abc-123',
  email: 'alice@example.com',
  firstName: 'Alice',
  lastName: 'Smith',
  createdAt: '2026-01-01T00:00:00Z',
};

describe('UserFormComponent', () => {
  let userServiceSpy: jasmine.SpyObj<UserService>;

  beforeEach(async () => {
    userServiceSpy = jasmine.createSpyObj('UserService', ['getById', 'update']);
    userServiceSpy.getById.and.returnValue(of(mockUser));

    await TestBed.configureTestingModule({
      imports: [UserFormComponent],
      providers: [
        { provide: UserService, useValue: userServiceSpy },
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            paramMap: of(convertToParamMap({ id: 'abc-123' })),
            snapshot: { paramMap: convertToParamMap({ id: 'abc-123' }) },
          },
        },
      ],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(UserFormComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should patch form with loaded user data', () => {
    const fixture = TestBed.createComponent(UserFormComponent);
    fixture.detectChanges();
    const comp = fixture.componentInstance;
    expect(comp.form.value).toEqual({
      email: 'alice@example.com',
      firstName: 'Alice',
      lastName: 'Smith',
    });
  });

  it('should not call update when form is invalid', () => {
    const fixture = TestBed.createComponent(UserFormComponent);
    fixture.detectChanges();
    const comp = fixture.componentInstance;
    comp.form.get('email')!.setValue('');
    comp.submit();
    expect(userServiceSpy.update).not.toHaveBeenCalled();
  });

  it('should call update with form values and route id on valid submit', () => {
    userServiceSpy.update.and.returnValue(of(mockUser));
    const fixture = TestBed.createComponent(UserFormComponent);
    fixture.detectChanges();
    fixture.componentInstance.submit();
    expect(userServiceSpy.update).toHaveBeenCalledWith({
      id: 'abc-123',
      email: 'alice@example.com',
      firstName: 'Alice',
      lastName: 'Smith',
    });
  });

  it('should set error signal when update fails', () => {
    userServiceSpy.update.and.returnValue(throwError(() => new Error('fail')));
    const fixture = TestBed.createComponent(UserFormComponent);
    fixture.detectChanges();
    fixture.componentInstance.submit();
    expect(fixture.componentInstance.error()).toBe('Failed to update user.');
  });

  it('invalid() should return false for untouched fields', () => {
    const fixture = TestBed.createComponent(UserFormComponent);
    expect(fixture.componentInstance.invalid('email')).toBeFalse();
  });
});
