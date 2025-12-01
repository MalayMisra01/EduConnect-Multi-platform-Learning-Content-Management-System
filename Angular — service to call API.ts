// web-angular/src/app/services/auth.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = '/api';
  constructor(private http: HttpClient) {}
  login(email: string, password: string) {
    return this.http.post<{ token: string }>(`${this.api}/auth/login`, { email, password });
  }
  register(payload: any) {
    return this.http.post(`${this.api}/auth/register`, payload);
  }
}
