import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { LoginComponent } from './login.component';
import { AuthService } from '../../../core/services/auth.service';
import { AuthTokenDto } from '../../../core/models/auth.model';

const mockToken: AuthTokenDto = {
  token: 'fake-token',
  expiresAt: '2099-01-01T00:00:00Z',
  user: { id: '1', email: 'a@b.com', firstName: 'A', lastName: 'B', createdAt: '2026-01-01T00:00:00Z' },
};

describe('LoginComponent', () => {
  let authSpy: jasmine.SpyObj<AuthService>;

  beforeEach(async () => {
    authSpy = jasmine.createSpyObj('AuthService', ['login'], {
      isAuthenticated: () => false,
      token: () => null,
    });

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        { provide: AuthService, useValue: authSpy },
        provideRouter([]),
      ],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should have an invalid form initially', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    expect(fixture.componentInstance.form.invalid).toBeTrue();
  });

  it('should not call login when form is invalid', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.componentInstance.submit();
    expect(authSpy.login).not.toHaveBeenCalled();
  });

  it('should call login with form values on valid submit', () => {
    authSpy.login.and.returnValue(of(mockToken));
    const fixture = TestBed.createComponent(LoginComponent);
    const comp = fixture.componentInstance;
    comp.form.setValue({ email: 'test@example.com', password: 'secret' });
    comp.submit();
    expect(authSpy.login).toHaveBeenCalledWith({ email: 'test@example.com', password: 'secret' });
  });

  it('should set error signal on login failure', () => {
    authSpy.login.and.returnValue(throwError(() => new Error('fail')));
    const fixture = TestBed.createComponent(LoginComponent);
    const comp = fixture.componentInstance;
    comp.form.setValue({ email: 'test@example.com', password: 'wrong' });
    comp.submit();
    expect(comp.error()).toBe('Invalid email or password.');
  });

  it('invalid() should return false for untouched fields', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    expect(fixture.componentInstance.invalid('email')).toBeFalse();
  });

  it('invalid() should return true for touched invalid fields', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    const ctrl = fixture.componentInstance.form.get('email')!;
    ctrl.markAsTouched();
    expect(fixture.componentInstance.invalid('email')).toBeTrue();
  });
});
