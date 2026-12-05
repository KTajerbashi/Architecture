import { Injectable } from '@angular/core';
import { BaseService } from './base.service';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export abstract class ApiService extends BaseService {
  protected baseUrl = '/api';
  constructor(protected http: HttpClient) {
    super();
  }

  // GET
  protected get<T>(action: string, params?: HttpParams): Observable<IJsonResult<T>> {
    return this.http.get<IJsonResult<T>>(`${this.baseUrl}/${action}`, { params });
  }

  // POST
  protected post<T>(action: string, body: any): Observable<IJsonResult<T>> {
    return this.http.post<IJsonResult<T>>(`${this.baseUrl}/${action}`, body);
  }

  // PUT
  protected put<T>(action: string, body: any): Observable<IJsonResult<T>> {
    return this.http.put<IJsonResult<T>>(`${this.baseUrl}/${action}`, body);
  }

  // DELETE
  protected delete<T>(action: string, params?: HttpParams): Observable<IJsonResult<T>> {
    return this.http.delete<IJsonResult<T>>(`${this.baseUrl}/${action}`, { params });
  }
}
