import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="auth-page">
      <div class="auth-hero">
        <div class="hero-brand">
          <div class="hero-logo">C</div>
          <span>CoreOps</span>
        </div>
        <h1>Create your CoreOps workspace account</h1>
        <p>
          Register once to manage all 10 business modules with full Create, Read, Update,
          and Delete workflows backed by ASP.NET Web API 2 and MySQL.
        </p>
        <div class="hero-features">
          <div class="hf-item"><span class="hf-dot"></span> PBKDF2-SHA256 Password Hashing</div>
          <div class="hf-item"><span class="hf-dot"></span> Instant Sidebar Access to 10 Modules</div>
          <div class="hf-item"><span class="hf-dot"></span> Search, Filter, Pagination &amp; Validation</div>
        </div>
      </div>

      <div class="auth-panel">
        <div class="auth-card">
          <h2>Create Account</h2>
          <p class="auth-sub">Fill in your details below to register.</p>

          @if (error()) {
            <div class="alert alert-danger">{{ error() }}</div>
          }

          <form (ngSubmit)="onSubmit()" #f="ngForm" class="auth-form">
            <div class="form-group">
              <label class="form-label" for="fullName">Full Name <span class="req">*</span></label>
              <input
                id="fullName"
                name="fullName"
                type="text"
                class="form-control"
                [(ngModel)]="fullName"
                required
                minlength="2"
                placeholder="Jane Doe" />
            </div>

            <div class="form-group">
              <label class="form-label" for="email">Email Address <span class="req">*</span></label>
              <input
                id="email"
                name="email"
                type="email"
                class="form-control"
                [(ngModel)]="email"
                required
                email
                placeholder="jane@company.com" />
            </div>

            <div class="form-group">
              <label class="form-label" for="phone">Phone Number</label>
              <input
                id="phone"
                name="phone"
                type="text"
                class="form-control"
                [(ngModel)]="phone"
                placeholder="+91-9876543210" />
            </div>

            <div class="form-row">
              <div class="form-group">
                <label class="form-label" for="password">Password <span class="req">*</span></label>
                <input
                  id="password"
                  name="password"
                  type="password"
                  class="form-control"
                  [(ngModel)]="password"
                  required
                  minlength="6"
                  placeholder="Min. 6 characters" />
              </div>

              <div class="form-group">
                <label class="form-label" for="confirmPassword">Confirm Password <span class="req">*</span></label>
                <input
                  id="confirmPassword"
                  name="confirmPassword"
                  type="password"
                  class="form-control"
                  [(ngModel)]="confirmPassword"
                  required
                  minlength="6"
                  placeholder="Re-enter password" />
              </div>
            </div>

            @if (confirmPassword && password !== confirmPassword) {
              <div class="field-error">Passwords do not match.</div>
            }

            <button
              type="submit"
              class="btn btn-primary btn-block"
              [disabled]="loading() || f.invalid || password !== confirmPassword">
              @if (loading()) {
                <span class="spinner spinner-light"></span>
                Creating account...
              } @else {
                Create Account
              }
            </button>
          </form>

          <p class="auth-switch">
            Already have an account?
            <a routerLink="/login">Sign in</a>
          </p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .auth-page {
      min-height: 100vh;
      display: grid;
      grid-template-columns: 1.05fr 1fr;
      background: var(--bg);
    }
    .auth-hero {
      background: linear-gradient(155deg, #0f172a 0%, #1e1b4b 55%, #312e81 100%);
      color: #f8fafc;
      padding: 56px 64px;
      display: flex;
      flex-direction: column;
      justify-content: center;
    }
    .hero-brand {
      display: flex;
      align-items: center;
      gap: 12px;
      font-size: 20px;
      font-weight: 700;
      margin-bottom: 40px;
    }
    .hero-logo {
      width: 42px;
      height: 42px;
      border-radius: 12px;
      background: linear-gradient(135deg, #6366f1, #4f46e5);
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 800;
      font-size: 22px;
      box-shadow: 0 8px 24px rgba(79, 70, 229, 0.45);
    }
    .auth-hero h1 { font-size: 36px; line-height: 1.18; margin: 0 0 18px; font-weight: 700; max-width: 460px; }
    .auth-hero p { color: #cbd5e1; font-size: 15.5px; line-height: 1.65; max-width: 460px; margin: 0 0 36px; }
    .hero-features { display: flex; flex-direction: column; gap: 12px; }
    .hf-item { display: flex; align-items: center; gap: 10px; font-size: 14px; color: #e2e8f0; }
    .hf-dot { width: 8px; height: 8px; border-radius: 50%; background: #818cf8; }

    .auth-panel { display: flex; align-items: center; justify-content: center; padding: 40px 24px; }
    .auth-card {
      width: 100%;
      max-width: 470px;
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: var(--radius-lg);
      padding: 36px 34px;
      box-shadow: var(--shadow);
    }
    .auth-card h2 { margin: 0 0 6px; font-size: 24px; font-weight: 700; }
    .auth-sub { margin: 0 0 22px; color: var(--text-muted); font-size: 14px; }
    .auth-form { display: flex; flex-direction: column; gap: 15px; }
    .form-row { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .btn-block { width: 100%; height: 42px; margin-top: 6px; }
    .auth-switch { margin: 20px 0 0; text-align: center; font-size: 13.5px; color: var(--text-secondary); }
    .auth-switch a { font-weight: 600; }

    @media (max-width: 900px) {
      .auth-page { grid-template-columns: 1fr; }
      .auth-hero { display: none; }
      .form-row { grid-template-columns: 1fr; }
    }
  `]
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  fullName = '';
  email = '';
  phone = '';
  password = '';
  confirmPassword = '';
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  onSubmit(): void {
    if (this.password !== this.confirmPassword) {
      this.error.set('Passwords do not match.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.auth.register({
      fullName: this.fullName,
      email: this.email,
      password: this.password,
      phone: this.phone || undefined
    }).subscribe({
      next: (res) => {
        this.loading.set(false);
        this.toast.success(`Account created! Welcome, ${res.user.fullName}.`);
        void this.router.navigateByUrl('/users').then((ok) => {
          if (!ok || this.router.url.startsWith('/login')) {
            window.location.assign('/users');
          }
        });
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.message || 'Registration failed. Please check your details and API server.');
      }
    });
  }
}
