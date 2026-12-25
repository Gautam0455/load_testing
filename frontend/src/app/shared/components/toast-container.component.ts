import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-toast-container',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="toast-stack">
      @for (toast of toastService.toasts(); track toast.id) {
        <div class="toast" [class]="'toast toast-' + toast.type" (click)="toastService.dismiss(toast.id)">
          <span class="toast-dot"></span>
          <span class="toast-msg">{{ toast.message }}</span>
          <button type="button" class="toast-close" aria-label="Dismiss">&times;</button>
        </div>
      }
    </div>
  `,
  styles: [`
    .toast-stack {
      position: fixed;
      top: 20px;
      right: 20px;
      z-index: 2000;
      display: flex;
      flex-direction: column;
      gap: 10px;
      max-width: 380px;
    }
    .toast {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 12px 16px;
      border-radius: 10px;
      background: #0f172a;
      color: #fff;
      font-size: 13.5px;
      font-weight: 500;
      box-shadow: 0 12px 30px rgba(15, 23, 42, 0.25);
      cursor: pointer;
      animation: slideIn 0.2s ease;
    }
    .toast-success { background: #065f46; }
    .toast-error   { background: #991b1b; }
    .toast-info    { background: #1e40af; }
    .toast-dot {
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: rgba(255,255,255,0.85);
      flex-shrink: 0;
    }
    .toast-msg { flex: 1; }
    .toast-close {
      background: transparent;
      border: 0;
      color: rgba(255,255,255,0.75);
      font-size: 18px;
      line-height: 1;
      cursor: pointer;
      padding: 0 2px;
    }
    @keyframes slideIn {
      from { opacity: 0; transform: translateX(20px); }
      to { opacity: 1; transform: translateX(0); }
    }
  `]
})
export class ToastContainerComponent {
  readonly toastService = inject(ToastService);
}
