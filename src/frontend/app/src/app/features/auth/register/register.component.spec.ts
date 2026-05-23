import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { RegisterComponent } from './register.component';
import { AuthService } from '../../../core/services/auth.service';
import { AuthTokenDto } from '../../../core/models/auth.model';

const mockToken: AuthTokenDto = {
  token: 'fake-token',
  expiresAt: '2099-01-01T00:00:00Z',
  user: { id: '1', email: 'a@b.com', firstName: 'A', lastName: 'B', createdAt: '2026-01-01T00:00:00Z' },
};

describe('RegisterComponent', () => {
  let authSpy: jasmine.SpyObj<AuthService>;

  beforeEach(async () => {
    authSpy = jasmine.createSpyObj('AuthService', ['register'], {
      isAuthenticated: () => false,
      token: () => null,
    });

    await TestBed.configureTestingModule({
      imports: [RegisterComponent],
      providers: [
        { provide: AuthService, useValue: authSpy },
        provideRouter([]),
      ],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should have an invalid form initially', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    expect(fixture.componentInstance.form.invalid).toBeTrue();
  });

  it('should not call register when form is invalid', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    fixture.componentInstance.submit();
    expect(authSpy.register).not.toHaveBeenCalled();
  });

  it('should reject passwords shorter than 8 characters', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    const comp = fixture.componentInstance;
    comp.form.setValue({ firstName: 'A', lastName: 'B', email: 'a@b.com', password: 'short' });
    expect(comp.form.get('password')?.invalid).toBeTrue();
  });

  it('should call register with form values on valid submit', () => {
    authSpy.register.and.returnValue(of(mockToken));
    const fixture = TestBed.createComponent(RegisterComponent);
    const comp = fixture.componentInstance;
    comp.form.setValue({ firstName: 'John', lastName: 'Doe', email: 'john@doe.com', password: 'password123' });
    comp.submit();
    expect(authSpy.register).toHaveBeenCalledWith({
      email: 'john@doe.com', password: 'password123', firstName: 'John', lastName: 'Doe',
    });
  });

  it('should set duplicate email error on 400 response', () => {
    authSpy.register.and.returnValue(throwError(() => ({ status: 400 })));
    const fixture = TestBed.createComponent(RegisterComponent);
    const comp = fixture.componentInstance;
    comp.form.setValue({ firstName: 'A', lastName: 'B', email: 'dupe@b.com', password: 'password123' });
    comp.submit();
    expect(comp.error()).toBe('Email is already registered.');
  });

  it('should set generic error on non-400 failure', () => {
    authSpy.register.and.returnValue(throwError(() => ({ status: 500 })));
    const fixture = TestBed.createComponent(RegisterComponent);
    const comp = fixture.componentInstance;
    comp.form.setValue({ firstName: 'A', lastName: 'B', email: 'a@b.com', password: 'password123' });
    comp.submit();
    expect(comp.error()).toBe('Registration failed.');
  });
});
