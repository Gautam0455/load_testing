import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from '../core/services/auth.service';

interface NavItem {
  path: string;
  label: string;
  group: string;
  icon: SafeHtml;
}

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="layout" [class.sidebar-collapsed]="collapsed()">
      <!-- Mobile Overlay -->
      @if (mobileOpen()) {
        <div class="mobile-backdrop" (click)="mobileOpen.set(false)"></div>
      }

      <!-- Sidebar -->
      <aside class="sidebar" [class.mobile-open]="mobileOpen()">
        <div class="brand">
          <div class="brand-logo">C</div>
          @if (!collapsed()) {
            <div class="brand-text">
              <div class="brand-name">CoreOps</div>
              <div class="brand-sub">Business Suite</div>
            </div>
          }
          <button type="button" class="collapse-btn" (click)="collapsed.set(!collapsed())" [title]="collapsed() ? 'Expand sidebar' : 'Collapse sidebar'">
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              @if (collapsed()) {
                <path d="M9 18l6-6-6-6"/>
              } @else {
                <path d="M15 18l-6-6 6-6"/>
              }
            </svg>
          </button>
        </div>

        <nav class="nav">
          @for (group of navGroups; track group.name) {
            @if (!collapsed()) {
              <div class="nav-group-label">{{ group.name }}</div>
            }
            @for (item of group.items; track item.path) {
              <a
                [routerLink]="item.path"
                routerLinkActive="active"
                class="nav-item"
                [title]="item.label"
                (click)="mobileOpen.set(false)">
                <span class="nav-icon" [innerHTML]="item.icon"></span>
                @if (!collapsed()) {
                  <span class="nav-label">{{ item.label }}</span>
                }
              </a>
            }
          }
        </nav>

        <div class="sidebar-footer">
          <div class="user-card">
            <div class="avatar">{{ userInitials() }}</div>
            @if (!collapsed()) {
              <div class="user-meta">
                <div class="user-name">{{ auth.user()?.fullName }}</div>
                <div class="user-role">{{ auth.user()?.role }}</div>
              </div>
            }
          </div>
          <button type="button" class="logout-btn" (click)="auth.logout()" [title]="'Sign out'">
            <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <path d="M9 21H5a2 2 0 01-2-2V5a2 2 0 012-2h4"/>
              <polyline points="16 17 21 12 16 7"/>
              <line x1="21" y1="12" x2="9" y2="12"/>
            </svg>
            @if (!collapsed()) {
              <span>Sign Out</span>
            }
          </button>
        </div>
      </aside>

      <!-- Main Column -->
      <div class="main">
        <header class="topbar">
          <div class="topbar-left">
            <button type="button" class="mobile-menu-btn" (click)="mobileOpen.set(true)" aria-label="Open menu">
              <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <line x1="3" y1="6" x2="21" y2="6"/>
                <line x1="3" y1="12" x2="21" y2="12"/>
                <line x1="3" y1="18" x2="21" y2="18"/>
              </svg>
            </button>
            <div class="breadcrumb">
              <span class="bc-root">Workspace</span>
              <span class="bc-sep">/</span>
              <span class="bc-current">{{ currentTitle() }}</span>
            </div>
          </div>

          <div class="topbar-right">
            <span class="env-pill">
              <span class="env-dot"></span>
              .NET 4.7.2 &bull; MySQL
            </span>
            <div class="topbar-user">
              <div class="avatar avatar-sm">{{ userInitials() }}</div>
              <div class="topbar-user-text">
                <span class="tu-name">{{ auth.user()?.fullName }}</span>
                <span class="tu-email">{{ auth.user()?.email }}</span>
              </div>
            </div>
          </div>
        </header>

        <main class="content">
          <router-outlet></router-outlet>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .layout {
      display: flex;
      min-height: 100vh;
      background: var(--bg);
    }

    .sidebar {
      width: var(--sidebar-width);
      background: var(--sidebar-bg);
      color: #cbd5e1;
      display: flex;
      flex-direction: column;
      position: fixed;
      top: 0;
      left: 0;
      bottom: 0;
      z-index: 40;
      transition: width 0.2s ease, transform 0.2s ease;
    }

    .layout.sidebar-collapsed .sidebar {
      width: 78px;
    }

    .brand {
      display: flex;
      align-items: center;
      gap: 11px;
      padding: 18px 16px;
      border-bottom: 1px solid rgba(255, 255, 255, 0.08);
    }

    .brand-logo {
      width: 36px;
      height: 36px;
      border-radius: 10px;
      background: linear-gradient(135deg, #6366f1, #4f46e5);
      color: #fff;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 800;
      font-size: 18px;
      flex-shrink: 0;
      box-shadow: 0 4px 12px rgba(79, 70, 229, 0.45);
    }

    .brand-text { flex: 1; min-width: 0; }
    .brand-name { color: #fff; font-weight: 700; font-size: 15.5px; line-height: 1.2; }
    .brand-sub { color: #94a3b8; font-size: 11.5px; }

    .collapse-btn {
      width: 28px;
      height: 28px;
      border-radius: 7px;
      border: 1px solid rgba(255, 255, 255, 0.12);
      background: transparent;
      color: #94a3b8;
      display: flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      flex-shrink: 0;
    }
    .collapse-btn:hover { background: var(--sidebar-hover); color: #fff; }

    .nav {
      flex: 1;
      overflow-y: auto;
      padding: 14px 12px;
      display: flex;
      flex-direction: column;
      gap: 3px;
    }

    .nav-group-label {
      font-size: 10.5px;
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.08em;
      color: #64748b;
      padding: 12px 10px 5px;
    }
    .nav-group-label:first-child { padding-top: 2px; }

    .nav-item {
      display: flex;
      align-items: center;
      gap: 11px;
      padding: 9.5px 11px;
      border-radius: 9px;
      color: #cbd5e1;
      font-size: 13.5px;
      font-weight: 500;
      transition: all 0.14s ease;
    }
    .nav-item:hover {
      background: var(--sidebar-hover);
      color: #fff;
    }
    .nav-item.active {
      background: var(--sidebar-active);
      color: #fff;
      box-shadow: 0 4px 12px rgba(79, 70, 229, 0.35);
    }

    .nav-icon {
      width: 20px;
      height: 20px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
      opacity: 0.92;
    }

    .layout.sidebar-collapsed .nav-item {
      justify-content: center;
      padding: 11px;
    }

    .sidebar-footer {
      border-top: 1px solid rgba(255, 255, 255, 0.08);
      padding: 14px 12px;
      display: flex;
      flex-direction: column;
      gap: 10px;
    }

    .user-card {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 6px;
    }
    .layout.sidebar-collapsed .user-card { justify-content: center; }

    .avatar {
      width: 36px;
      height: 36px;
      border-radius: 10px;
      background: rgba(99, 102, 241, 0.22);
      color: #c7d2fe;
      border: 1px solid rgba(99, 102, 241, 0.4);
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 700;
      font-size: 13px;
      flex-shrink: 0;
    }
    .avatar-sm {
      width: 34px;
      height: 34px;
      background: var(--primary-soft);
      color: var(--primary);
      border-color: #c7d2fe;
    }

    .user-meta { min-width: 0; flex: 1; }
    .user-name { color: #f8fafc; font-size: 13px; font-weight: 600; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
    .user-role { color: #94a3b8; font-size: 11.5px; }

    .logout-btn {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
      width: 100%;
      height: 36px;
      border-radius: 8px;
      border: 1px solid rgba(255, 255, 255, 0.12);
      background: rgba(255, 255, 255, 0.04);
      color: #e2e8f0;
      font-size: 13px;
      font-weight: 500;
      cursor: pointer;
      transition: all 0.15s ease;
    }
    .logout-btn:hover {
      background: rgba(220, 38, 38, 0.18);
      border-color: rgba(248, 113, 113, 0.35);
      color: #fecaca;
    }

    .main {
      flex: 1;
      margin-left: var(--sidebar-width);
      display: flex;
      flex-direction: column;
      min-width: 0;
      transition: margin-left 0.2s ease;
    }
    .layout.sidebar-collapsed .main { margin-left: 78px; }

    .topbar {
      height: 64px;
      background: var(--surface);
      border-bottom: 1px solid var(--border);
      padding: 0 28px;
      display: flex;
      align-items: center;
      justify-content: space-between;
      position: sticky;
      top: 0;
      z-index: 30;
    }

    .topbar-left { display: flex; align-items: center; gap: 14px; }
    .breadcrumb { display: flex; align-items: center; gap: 8px; font-size: 13.5px; }
    .bc-root { color: var(--text-muted); }
    .bc-sep { color: var(--border-strong); }
    .bc-current { font-weight: 600; color: var(--text); }

    .topbar-right { display: flex; align-items: center; gap: 18px; }

    .env-pill {
      display: inline-flex;
      align-items: center;
      gap: 7px;
      padding: 5px 12px;
      border-radius: 999px;
      background: var(--success-soft);
      color: var(--success);
      font-size: 12px;
      font-weight: 600;
    }
    .env-dot {
      width: 7px;
      height: 7px;
      border-radius: 50%;
      background: var(--success);
    }

    .topbar-user { display: flex; align-items: center; gap: 10px; }
    .topbar-user-text { display: flex; flex-direction: column; line-height: 1.2; }
    .tu-name { font-size: 13px; font-weight: 600; color: var(--text); }
    .tu-email { font-size: 11.5px; color: var(--text-muted); }

    .content {
      padding: 26px 28px 40px;
      flex: 1;
    }

    .mobile-menu-btn {
      display: none;
      width: 36px;
      height: 36px;
      border-radius: 8px;
      border: 1px solid var(--border);
      background: var(--surface);
      color: var(--text);
      align-items: center;
      justify-content: center;
      cursor: pointer;
    }

    .mobile-backdrop {
      display: none;
      position: fixed;
      inset: 0;
      background: rgba(15, 23, 42, 0.5);
      z-index: 35;
    }

    @media (max-width: 960px) {
      .sidebar { transform: translateX(-100%); width: var(--sidebar-width) !important; }
      .sidebar.mobile-open { transform: translateX(0); }
      .mobile-backdrop { display: block; }
      .mobile-menu-btn { display: inline-flex; }
      .collapse-btn { display: none; }
      .main { margin-left: 0 !important; }
      .topbar { padding: 0 16px; }
      .content { padding: 18px 16px 32px; }
      .env-pill, .topbar-user-text { display: none; }
    }
  `]
})
export class ShellComponent {
  readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly sanitizer = inject(DomSanitizer);

  readonly collapsed = signal(false);
  readonly mobileOpen = signal(false);
  readonly currentTitle = signal('Users');

  readonly navItems: NavItem[] = [
    { path: '/users',       label: 'Users',           group: 'Organization', icon: this.svg('M17 21v-2a4 4 0 00-4-4H5a4 4 0 00-4 4v2 M9 7a4 4 0 100 8 4 4 0 000-8z M23 21v-2a4 4 0 00-3-3.87') },
    { path: '/departments', label: 'Departments',     group: 'Organization', icon: this.svg('M3 21h18 M5 21V7l7-4 7 4v14 M9 21v-6h6v6') },
    { path: '/employees',   label: 'Employees',       group: 'Organization', icon: this.svg('M16 21v-2a4 4 0 00-4-4H6a4 4 0 00-4 4v2 M9 11a4 4 0 100-8 4 4 0 000 8z M20 8v6 M23 11h-6') },
    { path: '/categories',  label: 'Categories',      group: 'Inventory',    icon: this.svg('M4 4h6v6H4z M14 4h6v6h-6z M4 14h6v6H4z M14 14h6v6h-6z') },
    { path: '/suppliers',   label: 'Suppliers',       group: 'Inventory',    icon: this.svg('M1 3h15v13H1z M16 8h4l3 3v5h-7z M5.5 21a2.5 2.5 0 100-5 2.5 2.5 0 000 5z M18.5 21a2.5 2.5 0 100-5 2.5 2.5 0 000 5z') },
    { path: '/products',    label: 'Products',        group: 'Inventory',    icon: this.svg('M21 16V8a2 2 0 00-1-1.73l-7-4a2 2 0 00-2 0l-7 4A2 2 0 003 8v8a2 2 0 001 1.73l7 4a2 2 0 002 0l7-4A2 2 0 0021 16z') },
    { path: '/customers',   label: 'Customers',       group: 'Sales & CRM',  icon: this.svg('M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2 M12 11a4 4 0 100-8 4 4 0 000 8z') },
    { path: '/orders',      label: 'Orders',          group: 'Sales & CRM',  icon: this.svg('M6 2L3 6v14a2 2 0 002 2h14a2 2 0 002-2V6l-3-4z M3 6h18 M16 10a4 4 0 01-8 0') },
    { path: '/invoices',    label: 'Invoices',        group: 'Sales & CRM',  icon: this.svg('M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z M14 2v6h6 M8 13h8 M8 17h5') },
    { path: '/tickets',     label: 'Support Tickets', group: 'Support',      icon: this.svg('M21 15a2 2 0 01-2 2H7l-4 4V5a2 2 0 012-2h14a2 2 0 012 2z') }
  ];

  readonly navGroups = ['Organization', 'Inventory', 'Sales & CRM', 'Support'].map((name) => ({
    name,
    items: this.navItems.filter((i) => i.group === name)
  }));

  constructor() {
    this.syncTitle(this.router.url);
    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe((e) => this.syncTitle(e.urlAfterRedirects));
  }

  userInitials(): string {
    const name = this.auth.user()?.fullName?.trim() || 'U';
    return name.split(/\s+/).slice(0, 2).map((p) => p[0]?.toUpperCase() ?? '').join('');
  }

  private syncTitle(url: string): void {
    const match = this.navItems.find((i) => url.startsWith(i.path));
    this.currentTitle.set(match ? match.label : 'Dashboard');
  }

  private svg(paths: string): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(
      `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="${paths}"/></svg>`
    );
  }
}
