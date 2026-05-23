import { TestBed } from '@angular/core/testing';
import { LoadingSpinnerComponent } from './loading-spinner.component';
import { LoadingService } from '../../../core/services/loading.service';

describe('LoadingSpinnerComponent', () => {
  let loadingService: LoadingService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoadingSpinnerComponent],
    }).compileComponents();

    loadingService = TestBed.inject(LoadingService);
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(LoadingSpinnerComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should not render spinner when not loading', () => {
    const fixture = TestBed.createComponent(LoadingSpinnerComponent);
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('.spinner-border')).toBeNull();
  });

  it('should render spinner overlay when loading starts', () => {
    const fixture = TestBed.createComponent(LoadingSpinnerComponent);
    loadingService.start();
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('.loading-overlay')).toBeTruthy();
    expect(el.querySelector('.spinner-border')).toBeTruthy();
    loadingService.stop();
  });

  it('should hide spinner after loading stops', () => {
    const fixture = TestBed.createComponent(LoadingSpinnerComponent);
    loadingService.start();
    fixture.detectChanges();
    loadingService.stop();
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('.spinner-border')).toBeNull();
  });
});
