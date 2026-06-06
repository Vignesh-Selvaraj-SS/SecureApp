import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable()
export class UsersService {
  private readonly apiBase = 'http://localhost:5248/api/Users';

  constructor(private http: HttpClient) {}

  getAll(): Observable<any> {
    return this.http.get(this.apiBase);
  }

  getProfile(token: string): Observable<any> {
    return this.http.get(`${this.apiBase}/profile`, {
      headers: { Authorization: `Bearer ${token}` }
    });
  }
}
