import { Component, Input, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CrudPageConfig, FormField, LookupItem } from '../../core/models/crud.models';
import { ApiService } from '../../core/services/api.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-crud-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page">
      <!-- Page Header -->
      <div class="page-header">
        <div>
          <h1 class="page-title">{{ config.title }}</h1>
          <p class="page-subtitle">{{ config.subtitle }}</p>
        </div>
        <div class="header-actions">
          <button type="button" class="btn btn-secondary" (click)="loadData()" [disabled]="loading()">
            <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <polyline points="23 4 23 10 17 10"/>
              <path d="M20.49 15a9 9 0 11-2.12-9.36L23 10"/>
            </svg>
            Refresh
          </button>
          <button type="button" class="btn btn-primary" (click)="openCreate()">
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2">
              <line x1="12" y1="5" x2="12" y2="19"/>
              <line x1="5" y1="12" x2="19" y2="12"/>
            </svg>
            Add {{ config.singular }}
          </button>
        </div>
      </div>

      <!-- KPI Strip -->
      <div class="stats-grid">
        @for (stat of config.stats; track stat.key) {
          <div class="stat-card" [class]="'stat-card tone-' + stat.tone">
            <div class="stat-label">{{ stat.label }}</div>
            <div class="stat-value">{{ stats()[stat.key] ?? 0 }}</div>
          </div>
        }
      </div>

      <!-- Table Card -->
      <div class="card">
        <div class="toolbar">
          <div class="search-wrap">
            <svg class="search-icon" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
              <circle cx="11" cy="11" r="8"/>
              <line x1="21" y1="21" x2="16.65" y2="16.65"/>
            </svg>
            <input
              type="text"
              class="search-input"
              [placeholder]="config.searchPlaceholder"
              [(ngModel)]="searchText"
              (ngModelChange)="onSearchChange()" />
            @if (searchText) {
              <button type="button" class="clear-search" (click)="clearSearch()">&times;</button>
            }
          </div>

          <div class="toolbar-right">
            <select class="filter-select" [(ngModel)]="statusFilter" (ngModelChange)="onFilterChange()">
              <option value="">All Statuses</option>
              @for (opt of config.statusOptions; track opt) {
                <option [value]="opt">{{ opt }}</option>
              }
            </select>

            <select class="filter-select" [(ngModel)]="pageSize" (ngModelChange)="onFilterChange()">
              <option [ngValue]="5">5 / page</option>
              <option [ngValue]="10">10 / page</option>
              <option [ngValue]="20">20 / page</option>
              <option [ngValue]="50">50 / page</option>
            </select>
          </div>
        </div>

        @if (loadError()) {
          <div class="error-banner">
            <strong>Unable to load records:</strong> {{ loadError() }}
            <button type="button" class="btn btn-sm btn-secondary" (click)="loadData()">Retry</button>
          </div>
        }

        <div class="table-wrap">
          <table class="data-table">
            <thead>
              <tr>
                @for (col of config.columns; track col.key) {
                  <th>{{ col.label }}</th>
                }
                <th class="actions-col">Actions</th>
              </tr>
            </thead>
            <tbody>
              @if (loading()) {
                <tr>
                  <td [attr.colspan]="config.columns.length + 1" class="state-cell">
                    <div class="loading-inline">
                      <span class="spinner"></span>
                      <span>Loading {{ config.title.toLowerCase() }}...</span>
                    </div>
                  </td>
                </tr>
              } @else if (items().length === 0) {
                <tr>
                  <td [attr.colspan]="config.columns.length + 1" class="state-cell">
                    <div class="empty-state">
                      <div class="empty-title">No {{ config.title.toLowerCase() }} found</div>
                      <div class="empty-sub">
                        @if (searchText || statusFilter) {
                          Try adjusting your search or filter criteria.
                        } @else {
                          Click "Add {{ config.singular }}" to create your first record.
                        }
                      </div>
                    </div>
                  </td>
                </tr>
              } @else {
                @for (row of items(); track row['id']) {
                  <tr>
                    @for (col of config.columns; track col.key) {
                      <td>
                        @switch (col.type) {
                          @case ('code') {
                            <span class="code-pill">{{ row[col.key] }}</span>
                          }
                          @case ('badge') {
                            <span class="badge" [ngClass]="badgeClass(row[col.key])">{{ row[col.key] }}</span>
                          }
                          @case ('currency') {
                            <span class="mono">{{ formatCurrency(row[col.key]) }}</span>
                          }
                          @case ('number') {
                            <span class="mono">{{ row[col.key] }}</span>
                          }
                          @case ('rating') {
                            <span class="rating-pill">&#9733; {{ formatRating(row[col.key]) }}</span>
                          }
                          @case ('date') {
                            <span>{{ formatDate(row[col.key]) }}</span>
                          }
                          @case ('datetime') {
                            <span class="muted">{{ formatDate(row[col.key]) }}</span>
                          }
                          @default {
                            <div class="cell-primary">{{ row[col.key] ?? '—' }}</div>
                            @if (col.subKey && row[col.subKey]) {
                              <div class="cell-sub">{{ row[col.subKey] }}</div>
                            }
                          }
                        }
                      </td>
                    }
                    <td class="actions-col">
                      <div class="action-group">
                        <button type="button" class="btn-icon view" title="View details" (click)="openView(row)">
                          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                            <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/>
                            <circle cx="12" cy="12" r="3"/>
                          </svg>
                        </button>
                        <button type="button" class="btn-icon" title="Edit" (click)="openEdit(row)">
                          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                            <path d="M11 4H4a2 2 0 00-2 2v14a2 2 0 002 2h14a2 2 0 002-2v-7"/>
                            <path d="M18.5 2.5a2.121 2.121 0 013 3L12 15l-4 1 1-4 9.5-9.5z"/>
                          </svg>
                        </button>
                        <button type="button" class="btn-icon danger" title="Delete" (click)="confirmDelete(row)">
                          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                            <polyline points="3 6 5 6 21 6"/>
                            <path d="M19 6l-1 14a2 2 0 01-2 2H8a2 2 0 01-2-2L5 6"/>
                            <path d="M10 11v6M14 11v6"/>
                            <path d="M9 6V4a1 1 0 011-1h4a1 1 0 011 1v2"/>
                          </svg>
                        </button>
                      </div>
                    </td>
                  </tr>
                }
              }
            </tbody>
          </table>
        </div>

        <!-- Pagination -->
        <div class="pagination-bar">
          <div class="page-info">
            Showing <strong>{{ startIndex() }}</strong>&ndash;<strong>{{ endIndex() }}</strong> of <strong>{{ totalCount() }}</strong> records
          </div>
          <div class="page-controls">
            <button type="button" class="btn btn-sm btn-secondary" [disabled]="page() <= 1 || loading()" (click)="goPage(page() - 1)">Prev</button>
            @for (p of pageNumbers(); track p) {
              <button type="button" class="page-btn" [class.active]="p === page()" (click)="goPage(p)">{{ p }}</button>
            }
            <button type="button" class="btn btn-sm btn-secondary" [disabled]="page() >= totalPages() || loading()" (click)="goPage(page() + 1)">Next</button>
          </div>
        </div>
      </div>

      <!-- Create / Edit Modal -->
      @if (formModalOpen()) {
        <div class="modal-backdrop" (click)="closeForm()">
          <div class="modal-card" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>{{ editingId() ? 'Edit ' + config.singular : 'Add New ' + config.singular }}</h3>
              <button type="button" class="btn-icon" (click)="closeForm()" aria-label="Close">&times;</button>
            </div>

            <form (ngSubmit)="saveRecord()" #crudForm="ngForm">
              <div class="modal-body">
                @if (formError()) {
                  <div class="alert alert-danger">{{ formError() }}</div>
                }

                <div class="form-grid">
                  @for (field of config.fields; track field.key) {
                    <div class="form-group" [class.col-span-2]="field.colSpan === 2">
                      <label class="form-label" [for]="'f_' + field.key">
                        {{ field.label }}
                        @if (isFieldRequired(field)) {
                          <span class="req">*</span>
                        }
                      </label>

                      @switch (field.type) {
                        @case ('select') {
                          <select
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)">
                            @for (opt of field.options ?? []; track opt) {
                              <option [value]="opt">{{ opt }}</option>
                            }
                          </select>
                        }
                        @case ('lookup') {
                          <select
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)">
                            <option [ngValue]="null">Select {{ field.label }}</option>
                            @for (item of lookups()[field.key] ?? []; track item.id) {
                              <option [ngValue]="item.id">
                                {{ item.label }}{{ item.extra ? ' (' + item.extra + ')' : '' }}
                              </option>
                            }
                          </select>
                        }
                        @case ('textarea') {
                          <textarea
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)"
                            [placeholder]="field.placeholder ?? ''"></textarea>
                        }
                        @case ('number') {
                          <input
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            type="number"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)"
                            [attr.min]="field.min"
                            [attr.max]="field.max"
                            [attr.step]="field.step ?? 'any'"
                            [placeholder]="field.placeholder ?? ''" />
                        }
                        @case ('date') {
                          <input
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            type="date"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)" />
                        }
                        @case ('password') {
                          <input
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            type="password"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)"
                            [attr.minlength]="field.minLength"
                            [placeholder]="editingId() ? 'Leave blank to keep current password' : (field.placeholder ?? 'Min. 6 characters')" />
                        }
                        @default {
                          <input
                            [id]="'f_' + field.key"
                            [name]="field.key"
                            [type]="field.type"
                            class="form-control"
                            [(ngModel)]="formModel[field.key]"
                            [required]="isFieldRequired(field)"
                            [email]="field.type === 'email'"
                            [attr.minlength]="field.minLength"
                            [placeholder]="field.placeholder ?? ''" />
                        }
                      }

                      @if (field.hint) {
                        <span class="form-hint">{{ field.hint }}</span>
                      }
                    </div>
                  }
                </div>
              </div>

              <div class="modal-footer">
                <button type="button" class="btn btn-secondary" (click)="closeForm()" [disabled]="saving()">Cancel</button>
                <button type="submit" class="btn btn-primary" [disabled]="saving() || crudForm.invalid">
                  @if (saving()) {
                    <span class="spinner spinner-light"></span>
                    Saving...
                  } @else {
                    {{ editingId() ? 'Save Changes' : 'Create ' + config.singular }}
                  }
                </button>
              </div>
            </form>
          </div>
        </div>
      }

      <!-- View Details Modal -->
      @if (viewRecord()) {
        <div class="modal-backdrop" (click)="viewRecord.set(null)">
          <div class="modal-card modal-sm" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>{{ config.singular }} Details</h3>
              <button type="button" class="btn-icon" (click)="viewRecord.set(null)">&times;</button>
            </div>
            <div class="modal-body">
              <dl class="detail-list">
                @for (col of config.columns; track col.key) {
                  <div class="detail-row">
                    <dt>{{ col.label }}</dt>
                    <dd>
                      @if (col.type === 'badge') {
                        <span class="badge" [ngClass]="badgeClass(viewRecord()![col.key])">{{ viewRecord()![col.key] }}</span>
                      } @else if (col.type === 'currency') {
                        {{ formatCurrency(viewRecord()![col.key]) }}
                      } @else if (col.type === 'date' || col.type === 'datetime') {
                        {{ formatDate(viewRecord()![col.key]) }}
                      } @else {
                        {{ viewRecord()![col.key] ?? '—' }}
                      }
                    </dd>
                  </div>
                }
                @for (f of extraDetailFields(); track f.key) {
                  <div class="detail-row">
                    <dt>{{ f.label }}</dt>
                    <dd>{{ viewRecord()![f.key] ?? '—' }}</dd>
                  </div>
                }
              </dl>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" (click)="viewRecord.set(null)">Close</button>
              <button type="button" class="btn btn-primary" (click)="editFromView()">Edit {{ config.singular }}</button>
            </div>
          </div>
        </div>
      }

      <!-- Delete Confirmation Modal -->
      @if (deleteTarget()) {
        <div class="modal-backdrop" (click)="deleteTarget.set(null)">
          <div class="modal-card modal-sm" (click)="$event.stopPropagation()">
            <div class="modal-header">
              <h3>Delete {{ config.singular }}</h3>
              <button type="button" class="btn-icon" (click)="deleteTarget.set(null)">&times;</button>
            </div>
            <div class="modal-body">
              <p class="delete-msg">
                Are you sure you want to permanently delete this {{ config.singular.toLowerCase() }}
                (<strong>#{{ deleteTarget()!['id'] }}</strong>)? This action cannot be undone.
              </p>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" (click)="deleteTarget.set(null)" [disabled]="deleting()">Cancel</button>
              <button type="button" class="btn btn-danger" (click)="executeDelete()" [disabled]="deleting()">
                @if (deleting()) {
                  <span class="spinner spinner-light"></span>
                  Deleting...
                } @else {
                  Delete
                }
              </button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .page { display: flex; flex-direction: column; gap: 20px; }

    .page-header {
      display: flex;
      align-items: flex-end;
      justify-content: space-between;
      gap: 16px;
      flex-wrap: wrap;
    }
    .page-title { margin: 0; font-size: 24px; font-weight: 700; letter-spacing: -0.02em; }
    .page-subtitle { margin: 4px 0 0; color: var(--text-muted); font-size: 13.5px; }
    .header-actions { display: flex; align-items: center; gap: 10px; }

    .stats-grid {
      display: grid;
      grid-template-columns: repeat(3, minmax(0, 1fr));
      gap: 16px;
    }
    .stat-card {
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: var(--radius);
      padding: 18px 20px;
      box-shadow: var(--shadow-sm);
      border-left: 4px solid var(--primary);
    }
    .stat-card.tone-success { border-left-color: var(--success); }
    .stat-card.tone-warning { border-left-color: var(--warning); }
    .stat-label { font-size: 12.5px; font-weight: 600; color: var(--text-muted); }
    .stat-value { font-size: 28px; font-weight: 700; margin-top: 4px; color: var(--text); }

    .card {
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: var(--radius-lg);
      box-shadow: var(--shadow-sm);
      overflow: hidden;
    }

    .toolbar {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 12px;
      padding: 16px 20px;
      border-bottom: 1px solid var(--border);
      flex-wrap: wrap;
    }

    .search-wrap { position: relative; flex: 1; min-width: 220px; max-width: 380px; }
    .search-icon { position: absolute; left: 12px; top: 50%; transform: translateY(-50%); color: var(--text-muted); pointer-events: none; }
    .search-input {
      width: 100%;
      height: 38px;
      padding: 0 32px 0 36px;
      border: 1px solid var(--border-strong);
      border-radius: var(--radius-sm);
      background: var(--surface-muted);
      color: var(--text);
    }
    .search-input:focus { outline: none; border-color: var(--primary); background: var(--surface); box-shadow: 0 0 0 3px rgba(79, 70, 229, 0.12); }
    .clear-search {
      position: absolute;
      right: 8px;
      top: 50%;
      transform: translateY(-50%);
      border: 0;
      background: transparent;
      color: var(--text-muted);
      font-size: 18px;
      cursor: pointer;
    }

    .toolbar-right { display: flex; align-items: center; gap: 10px; }
    .filter-select {
      height: 38px;
      padding: 0 10px;
      border: 1px solid var(--border-strong);
      border-radius: var(--radius-sm);
      background: var(--surface);
      color: var(--text);
      font-size: 13px;
    }

    .error-banner {
      margin: 16px 20px 0;
      padding: 12px 14px;
      border-radius: var(--radius-sm);
      background: var(--danger-soft);
      color: var(--danger);
      border: 1px solid #fecaca;
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 12px;
      font-size: 13px;
    }

    .table-wrap { overflow-x: auto; }
    .data-table { width: 100%; border-collapse: collapse; min-width: 720px; }
    .data-table thead th {
      text-align: left;
      padding: 12px 18px;
      font-size: 11.5px;
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
      color: var(--text-muted);
      background: var(--surface-muted);
      border-bottom: 1px solid var(--border);
      white-space: nowrap;
    }
    .data-table tbody td {
      padding: 13px 18px;
      border-bottom: 1px solid var(--border);
      font-size: 13.5px;
      color: var(--text);
      vertical-align: middle;
    }
    .data-table tbody tr:last-child td { border-bottom: 0; }
    .data-table tbody tr:hover { background: #f8faff; }

    .cell-primary { font-weight: 500; }
    .cell-sub { font-size: 12px; color: var(--text-muted); margin-top: 1px; }
    .code-pill {
      display: inline-block;
      padding: 3px 8px;
      border-radius: 6px;
      background: #f1f5f9;
      color: #334155;
      font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
      font-size: 12px;
      font-weight: 600;
    }
    .rating-pill { color: #d97706; font-weight: 600; }
    .mono { font-variant-numeric: tabular-nums; font-weight: 500; }
    .muted { color: var(--text-muted); }

    .actions-col { text-align: right !important; width: 120px; white-space: nowrap; }
    .action-group { display: inline-flex; align-items: center; gap: 2px; }

    .state-cell { padding: 48px 20px !important; text-align: center; }
    .loading-inline { display: inline-flex; align-items: center; gap: 10px; color: var(--text-muted); font-weight: 500; }
    .empty-title { font-weight: 600; font-size: 15px; color: var(--text); }
    .empty-sub { margin-top: 4px; color: var(--text-muted); font-size: 13px; }

    .pagination-bar {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 12px;
      padding: 13px 20px;
      border-top: 1px solid var(--border);
      background: var(--surface-muted);
      font-size: 13px;
      color: var(--text-secondary);
      flex-wrap: wrap;
    }
    .page-controls { display: flex; align-items: center; gap: 6px; }
    .page-btn {
      min-width: 32px;
      height: 32px;
      border-radius: 7px;
      border: 1px solid var(--border-strong);
      background: var(--surface);
      color: var(--text);
      font-size: 12.5px;
      font-weight: 600;
      cursor: pointer;
    }
    .page-btn.active { background: var(--primary); border-color: var(--primary); color: #fff; }

    .form-grid {
      display: grid;
      grid-template-columns: repeat(2, minmax(0, 1fr));
      gap: 15px;
    }
    .col-span-2 { grid-column: span 2; }

    .detail-list { margin: 0; display: flex; flex-direction: column; gap: 11px; }
    .detail-row { display: grid; grid-template-columns: 125px 1fr; gap: 10px; font-size: 13.5px; border-bottom: 1px dashed var(--border); padding-bottom: 8px; }
    .detail-row:last-child { border-bottom: 0; }
    .detail-row dt { color: var(--text-muted); font-weight: 600; }
    .detail-row dd { margin: 0; color: var(--text); word-break: break-word; }

    .delete-msg { margin: 0; color: var(--text-secondary); font-size: 14px; line-height: 1.6; }

    @media (max-width: 760px) {
      .stats-grid { grid-template-columns: 1fr; }
      .form-grid { grid-template-columns: 1fr; }
      .col-span-2 { grid-column: span 1; }
    }
  `]
})
export class CrudPageComponent implements OnInit {
  @Input({ required: true }) config!: CrudPageConfig;

  private readonly api = inject(ApiService);
  private readonly toast = inject(ToastService);

  readonly items = signal<Record<string, any>[]>([]);
  readonly totalCount = signal(0);
  readonly page = signal(1);
  readonly stats = signal<Record<string, number>>({});
  readonly loading = signal(false);
  readonly loadError = signal<string | null>(null);
  readonly lookups = signal<Record<string, LookupItem[]>>({});

  readonly formModalOpen = signal(false);
  readonly editingId = signal<number | null>(null);
  readonly saving = signal(false);
  readonly formError = signal<string | null>(null);

  readonly viewRecord = signal<Record<string, any> | null>(null);
  readonly deleteTarget = signal<Record<string, any> | null>(null);
  readonly deleting = signal(false);

  searchText = '';
  statusFilter = '';
  pageSize = 10;
  formModel: Record<string, any> = {};

  private searchTimer: any;

  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.totalCount() / this.pageSize)));
  readonly startIndex = computed(() => this.totalCount() === 0 ? 0 : (this.page() - 1) * this.pageSize + 1);
  readonly endIndex = computed(() => Math.min(this.totalCount(), this.page() * this.pageSize));
  readonly pageNumbers = computed(() => {
    const total = this.totalPages();
    const current = this.page();
    const start = Math.max(1, current - 2);
    const end = Math.min(total, start + 4);
    const pages: number[] = [];
    for (let i = start; i <= end; i++) pages.push(i);
    return pages;
  });

  readonly extraDetailFields = computed(() => {
    const shown = new Set(this.config.columns.map((c) => c.key));
    return this.config.fields.filter((f) => f.type !== 'password' && f.type !== 'lookup' && !shown.has(f.key));
  });

  ngOnInit(): void {
    this.loadData();
    this.loadLookups();
  }

  loadData(): void {
    this.loading.set(true);
    this.loadError.set(null);

    this.api.list(this.config.endpoint, {
      search: this.searchText,
      status: this.statusFilter,
      page: this.page(),
      pageSize: this.pageSize
    }).subscribe({
      next: (res) => {
        this.items.set(res.items ?? []);
        this.totalCount.set(res.totalCount ?? 0);
        this.stats.set(res.stats ?? {});
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.loadError.set(err?.error?.message || 'Could not reach the .NET Web API server.');
      }
    });
  }

  private loadLookups(): void {
    const lookupFields = this.config.fields.filter((f) => f.type === 'lookup' && f.lookupEndpoint);
    for (const field of lookupFields) {
      this.api.lookup(field.lookupEndpoint!).subscribe({
        next: (list) => {
          this.lookups.update((curr) => ({ ...curr, [field.key]: list }));
        },
        error: () => {}
      });
    }
  }

  onSearchChange(): void {
    clearTimeout(this.searchTimer);
    this.searchTimer = setTimeout(() => {
      this.page.set(1);
      this.loadData();
    }, 280);
  }

  clearSearch(): void {
    this.searchText = '';
    this.page.set(1);
    this.loadData();
  }

  onFilterChange(): void {
    this.page.set(1);
    this.loadData();
  }

  goPage(target: number): void {
    if (target < 1 || target > this.totalPages() || target === this.page()) return;
    this.page.set(target);
    this.loadData();
  }

  openCreate(): void {
    this.editingId.set(null);
    this.formError.set(null);
    const model: Record<string, any> = {};
    for (const field of this.config.fields) {
      if (field.defaultValue !== undefined) {
        model[field.key] = field.defaultValue;
      } else if (field.type === 'lookup') {
        model[field.key] = null;
      } else if (field.type === 'number') {
        model[field.key] = field.min ?? 0;
      } else if (field.type === 'date') {
        model[field.key] = new Date().toISOString().slice(0, 10);
      } else {
        model[field.key] = '';
      }
    }
    this.formModel = model;
    this.loadLookups();
    this.formModalOpen.set(true);
  }

  openEdit(row: Record<string, any>): void {
    this.editingId.set(row['id']);
    this.formError.set(null);
    const model: Record<string, any> = {};
    for (const field of this.config.fields) {
      if (field.type === 'password') {
        model[field.key] = '';
      } else if (field.type === 'date' && row[field.key]) {
        model[field.key] = String(row[field.key]).slice(0, 10);
      } else {
        model[field.key] = row[field.key] ?? (field.type === 'lookup' ? null : '');
      }
    }
    this.formModel = model;
    this.loadLookups();
    this.formModalOpen.set(true);
  }

  closeForm(): void {
    if (this.saving()) return;
    this.formModalOpen.set(false);
    this.formError.set(null);
  }

  isFieldRequired(field: FormField): boolean {
    if (field.required) return true;
    if (field.requiredOnCreate && !this.editingId()) return true;
    return false;
  }

  saveRecord(): void {
    this.saving.set(true);
    this.formError.set(null);

    const payload: Record<string, any> = { ...this.formModel };
    for (const field of this.config.fields) {
      if (field.type === 'password' && this.editingId() && !payload[field.key]) {
        delete payload[field.key];
      }
    }

    const id = this.editingId();
    const req$ = id
      ? this.api.update(this.config.endpoint, id, payload)
      : this.api.create(this.config.endpoint, payload);

    req$.subscribe({
      next: () => {
        this.saving.set(false);
        this.formModalOpen.set(false);
        this.toast.success(`${this.config.singular} ${id ? 'updated' : 'created'} successfully.`);
        this.loadData();
      },
      error: (err) => {
        this.saving.set(false);
        this.formError.set(this.extractError(err));
      }
    });
  }

  openView(row: Record<string, any>): void {
    this.viewRecord.set(row);
  }

  editFromView(): void {
    const rec = this.viewRecord();
    if (!rec) return;
    this.viewRecord.set(null);
    this.openEdit(rec);
  }

  confirmDelete(row: Record<string, any>): void {
    this.deleteTarget.set(row);
  }

  executeDelete(): void {
    const target = this.deleteTarget();
    if (!target) return;
    this.deleting.set(true);

    this.api.remove(this.config.endpoint, target['id']).subscribe({
      next: () => {
        this.deleting.set(false);
        this.deleteTarget.set(null);
        this.toast.success(`${this.config.singular} deleted successfully.`);
        if (this.items().length === 1 && this.page() > 1) {
          this.page.update((p) => p - 1);
        }
        this.loadData();
      },
      error: (err) => {
        this.deleting.set(false);
        this.deleteTarget.set(null);
        this.toast.error(this.extractError(err));
      }
    });
  }

  badgeClass(val: string): string {
    const v = (val || '').toLowerCase();
    if (['active', 'paid', 'delivered', 'resolved', 'admin'].includes(v)) return 'badge-success';
    if (['pending', 'partial', 'processing', 'in progress', 'on leave', 'low stock', 'medium', 'manager', 'new'].includes(v)) return 'badge-warning';
    if (['overdue', 'cancelled', 'unpaid', 'high', 'out of stock'].includes(v)) return 'badge-danger';
    if (['shipped', 'open', 'enterprise'].includes(v)) return 'badge-info';
    return 'badge-neutral';
  }

  formatCurrency(val: any): string {
    const num = Number(val ?? 0);
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(num);
  }

  formatRating(val: any): string {
    return Number(val ?? 0).toFixed(1);
  }

  formatDate(val: any): string {
    if (!val) return '—';
    const d = new Date(val);
    if (Number.isNaN(d.getTime())) return String(val);
    return d.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' });
  }

  private extractError(err: any): string {
    const body = err?.error;
    if (typeof body === 'string') return body;
    if (body?.message) return body.message;
    if (body?.modelState) {
      const msgs = Object.values(body.modelState).flat();
      if (msgs.length) return String(msgs[0]);
    }
    return 'Operation failed. Please verify your inputs and try again.';
  }
}
