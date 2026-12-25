export interface User {
  id: number;
  fullName: string;
  email: string;
  role: string;
  phone?: string;
  status: string;
  createdAt?: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export interface PagedResult<T = Record<string, any>> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  stats: Record<string, number>;
}

export interface LookupItem {
  id: number;
  label: string;
  extra?: string;
}

export type ColumnType = 'text' | 'currency' | 'date' | 'datetime' | 'badge' | 'code' | 'rating' | 'number';

export interface TableColumn {
  key: string;
  label: string;
  type?: ColumnType;
  subKey?: string;
}

export type FieldType = 'text' | 'email' | 'password' | 'number' | 'date' | 'select' | 'textarea' | 'lookup';

export interface FormField {
  key: string;
  label: string;
  type: FieldType;
  required?: boolean;
  requiredOnCreate?: boolean;
  placeholder?: string;
  defaultValue?: any;
  options?: string[];
  lookupEndpoint?: string;
  min?: number;
  max?: number;
  step?: string;
  minLength?: number;
  colSpan?: 1 | 2;
  hint?: string;
}

export interface StatMeta {
  key: string;
  label: string;
  tone: 'primary' | 'success' | 'warning';
}

export interface CrudPageConfig {
  endpoint: string;
  title: string;
  singular: string;
  subtitle: string;
  searchPlaceholder: string;
  statusOptions: string[];
  stats: StatMeta[];
  columns: TableColumn[];
  fields: FormField[];
  accentIcon: string;
}
