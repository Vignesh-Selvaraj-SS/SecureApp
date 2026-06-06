import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable()
export class AuthService {
  private readonly apiBase = 'http://localhost:5248/api/Auth';

  constructor(private http: HttpClient) {}

  register(payload: { email: string; password: string; firstName: string; lastName: string }): Observable<any> {
    return this.http.post(`${this.apiBase}/register`, payload);
  }

  login(payload: { email: string; password: string }): Observable<any> {
    return this.http.post(`${this.apiBase}/login`, payload);
  }

  me(token?: string): Observable<any> {
    return this.http.get(`${this.apiBase}/me`, {
      headers: token ? { Authorization: `Bearer ${token}` } : undefined
    });
  }
}
