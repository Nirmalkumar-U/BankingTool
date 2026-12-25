import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { BehaviorSubject } from 'rxjs';
import { AppComponent } from './app.component';
import { EmitterService } from './core/emitter.service';
import { IndexedDbServiceService } from './core/indexedDBService/indexed-db-service.service';
import { LocalStorageService } from './core/local-storage.service';
import { AuthService } from './core/service/auth.service';

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [AppComponent],
      providers: [
        provideRouter([]),
        { provide: EmitterService, useValue: { loginEmitter: new BehaviorSubject(false) } },
        { provide: LocalStorageService, useValue: { getItem: vi.fn(() => null) } },
        { provide: IndexedDbServiceService, useValue: { initDb: vi.fn(() => Promise.resolve()), getAllData: vi.fn(() => Promise.resolve([])), getAll: vi.fn(() => Promise.resolve([])) } },
        { provide: AuthService, useValue: { isLogined$: new BehaviorSubject(false), logout: vi.fn() } }
      ],
      schemas: [NO_ERRORS_SCHEMA]
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
  });

  it('should create the app', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize login state', () => {
    component.ngOnInit();
    expect(component.isLogined).toBe(false);
  });
});
