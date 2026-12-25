import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="auth-page">
      <div class="auth-hero">
        <div class="hero-brand">
          <div class="hero-logo">C</div>
          <span>CoreOps</span>
        </div>
        <h1>Unified Business Operations &amp; CRUD Platform</h1>
        <p>
          Manage users, departments, employees, inventory, suppliers, customers, orders,
          invoices, and support tickets from one fast, secure workspace powered by
          <strong>.NET Framework 4.7.2</strong> and <strong>MySQL</strong>.
        </p>
        <div class="hero-features">
          <div class="hf-item"><span class="hf-dot"></span> 10 Full-Featured CRUD Modules</div>
          <div class="hf-item"><span class="hf-dot"></span> JWT-Secured ASP.NET Web API 2</div>
          <div class="hf-item"><span class="hf-dot"></span> Relational MySQL Database</div>
        </div>
      </div>

      <div class="auth-panel">
        <div class="auth-card">
          <h2>Welcome back</h2>
          <p class="auth-sub">Sign in to access your CoreOps dashboard.</p>

          @if (error()) {
            <div class="alert alert-danger">{{ error() }}</div>
          }

          <form (ngSubmit)="onSubmit()" #f="ngForm" class="auth-form">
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
                placeholder="you@company.com"
                autocomplete="email" />
            </div>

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
                placeholder="Enter your password"
                autocomplete="current-password" />
            </div>

            <button type="submit" class="btn btn-primary btn-block" [disabled]="loading() || f.invalid">
              @if (loading()) {
                <span class="spinner spinner-light"></span>
                Signing in...
              } @else {
                Sign In
              }
            </button>
          </form>

          <div class="demo-box">
            <div class="demo-title">Demo Admin Credentials</div>
            <div class="demo-creds">
              <code>admin&#64;coreops.local</code> &bull; <code>Admin&#64;123</code>
            </div>
            <button type="button" class="demo-fill" (click)="fillDemo()">Fill Demo Account</button>
          </div>

          <p class="auth-switch">
            Don't have an account?
            <a routerLink="/register">Create an account</a>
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
    .auth-hero h1 {
      font-size: 36px;
      line-height: 1.18;
      margin: 0 0 18px;
      font-weight: 700;
      max-width: 460px;
    }
    .auth-hero p {
      color: #cbd5e1;
      font-size: 15.5px;
      line-height: 1.65;
      max-width: 460px;
      margin: 0 0 36px;
    }
    .hero-features { display: flex; flex-direction: column; gap: 12px; }
    .hf-item { display: flex; align-items: center; gap: 10px; font-size: 14px; color: #e2e8f0; }
    .hf-dot { width: 8px; height: 8px; border-radius: 50%; background: #818cf8; }

    .auth-panel {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 40px 24px;
    }
    .auth-card {
      width: 100%;
      max-width: 430px;
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: var(--radius-lg);
      padding: 38px 36px;
      box-shadow: var(--shadow);
    }
    .auth-card h2 { margin: 0 0 6px; font-size: 24px; font-weight: 700; }
    .auth-sub { margin: 0 0 24px; color: var(--text-muted); font-size: 14px; }
    .auth-form { display: flex; flex-direction: column; gap: 16px; }
    .btn-block { width: 100%; height: 42px; margin-top: 6px; }

    .demo-box {
      margin-top: 22px;
      padding: 12px 14px;
      border-radius: var(--radius-sm);
      background: var(--primary-soft);
      border: 1px solid #c7d2fe;
      display: flex;
      flex-direction: column;
      gap: 4px;
      font-size: 12.5px;
    }
    .demo-title { font-weight: 700; color: var(--primary); }
    .demo-creds { color: var(--text-secondary); }
    .demo-creds code { background: rgba(255,255,255,0.7); padding: 1px 5px; border-radius: 4px; font-size: 12px; }
    .demo-fill {
      align-self: flex-start;
      margin-top: 4px;
      background: transparent;
      border: 0;
      padding: 0;
      color: var(--primary);
      font-weight: 600;
      font-size: 12px;
      cursor: pointer;
      text-decoration: underline;
    }

    .auth-switch {
      margin: 22px 0 0;
      text-align: center;
      font-size: 13.5px;
      color: var(--text-secondary);
    }
    .auth-switch a { font-weight: 600; }

    @media (max-width: 900px) {
      .auth-page { grid-template-columns: 1fr; }
      .auth-hero { display: none; }
    }
  `]
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  email = '';
  password = '';
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  fillDemo(): void {
    this.email = 'admin@coreops.local';
    this.password = 'Admin@123';
    this.error.set(null);
  }

  onSubmit(): void {
    if (!this.email || !this.password) return;
    this.loading.set(true);
    this.error.set(null);

    this.auth.login(this.email, this.password).subscribe({
      next: (res) => {
        this.loading.set(false);
        this.toast.success(`Welcome back, ${res.user.fullName}!`);
        void this.router.navigateByUrl('/users').then((ok) => {
          if (!ok || this.router.url.startsWith('/login')) {
            window.location.assign('/users');
          }
        });
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.message || 'Unable to sign in. Verify the API server is running.');
      }
    });
  }
}
