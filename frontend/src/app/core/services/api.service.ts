import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LookupItem, PagedResult } from '../models/crud.models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  list(endpoint: string, query: { search?: string; status?: string; page?: number; pageSize?: number }): Observable<PagedResult> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 10));

    if (query.search?.trim()) {
      params = params.set('search', query.search.trim());
    }
    if (query.status?.trim()) {
      params = params.set('status', query.status.trim());
    }

    return this.http.get<PagedResult>(`${this.baseUrl}/${endpoint}`, { params });
  }

  getById(endpoint: string, id: number): Observable<Record<string, any>> {
    return this.http.get<Record<string, any>>(`${this.baseUrl}/${endpoint}/${id}`);
  }

  lookup(endpoint: string): Observable<LookupItem[]> {
    return this.http.get<LookupItem[]>(`${this.baseUrl}/${endpoint}/lookup`);
  }

  create(endpoint: string, payload: Record<string, any>): Observable<Record<string, any>> {
    return this.http.post<Record<string, any>>(`${this.baseUrl}/${endpoint}`, payload);
  }

  update(endpoint: string, id: number, payload: Record<string, any>): Observable<Record<string, any>> {
    return this.http.put<Record<string, any>>(`${this.baseUrl}/${endpoint}/${id}`, payload);
  }

  remove(endpoint: string, id: number): Observable<{ success: boolean; message: string }> {
    return this.http.delete<{ success: boolean; message: string }>(`${this.baseUrl}/${endpoint}/${id}`);
  }
}
