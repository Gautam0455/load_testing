import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';
import { ShellComponent } from './layout/shell.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/auth/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/auth/register.component').then(m => m.RegisterComponent)
  },
  {
    path: '',
    component: ShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'users', pathMatch: 'full' },
      { path: 'users',       loadComponent: () => import('./pages/users/users.component').then(m => m.UsersComponent) },
      { path: 'departments', loadComponent: () => import('./pages/departments/departments.component').then(m => m.DepartmentsComponent) },
      { path: 'employees',   loadComponent: () => import('./pages/employees/employees.component').then(m => m.EmployeesComponent) },
      { path: 'categories',  loadComponent: () => import('./pages/categories/categories.component').then(m => m.CategoriesComponent) },
      { path: 'suppliers',   loadComponent: () => import('./pages/suppliers/suppliers.component').then(m => m.SuppliersComponent) },
      { path: 'products',    loadComponent: () => import('./pages/products/products.component').then(m => m.ProductsComponent) },
      { path: 'customers',   loadComponent: () => import('./pages/customers/customers.component').then(m => m.CustomersComponent) },
      { path: 'orders',      loadComponent: () => import('./pages/orders/orders.component').then(m => m.OrdersComponent) },
      { path: 'invoices',    loadComponent: () => import('./pages/invoices/invoices.component').then(m => m.InvoicesComponent) },
      { path: 'tickets',     loadComponent: () => import('./pages/tickets/tickets.component').then(m => m.TicketsComponent) }
    ]
  },
  { path: '**', redirectTo: '' }
];
