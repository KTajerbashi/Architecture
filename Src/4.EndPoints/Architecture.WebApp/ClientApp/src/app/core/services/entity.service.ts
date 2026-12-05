import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export abstract class EntityService extends ApiService {
  /**
   *
   */
  constructor(controller: String, http: HttpClient) {
    super(http);
    this.baseUrl = `${this.baseUrl}/${controller}/`;
  }
  // CREATE
  onCreate<T>(body: object, action: string = 'Create'): Observable<IJsonResult<T>> {
    return this.post<T>('', body);
  }

  // UPDATE
  onUpdate<T>(body: object): Observable<IJsonResult<T>> {
    return this.put<T>('', body);
  }

  // DELETE
  onDelete<T>(id: number | string): Observable<IJsonResult<T>> {
    return this.delete<T>(`/${id}`);
  }

  // GET ALL
  onGetAll<T>(params?: HttpParams): Observable<IJsonResult<T>> {
    return this.get<T>('', params);
  }

  // GET BY ID
  onGetById<T>(id: number | string): Observable<IJsonResult<T>> {
    return this.get<T>(`${id}`);
  }
}
