import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';
import { User } from '../models/user.interface';
import { API_BASE_URL } from '../config/api.config';

// Decode JWT token helper
function jwtDecode(token: string): any {
  try {
    return JSON.parse(atob(token.split('.')[1]));
  } catch (e) {
    return null;
  }
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${API_BASE_URL}/Auth`;
  private tokenKey = 'masti_token';
  
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();
  
  public get currentUserValue(): User | null { 
    return this.currentUserSubject.value; 
  }

  constructor(private http: HttpClient) { 
    this.loadUserFromToken();
  }

  // ==== HTTP Calls ====

  login(credentials: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials).pipe(
      tap(response => {
        if (response && response.token) {
          this.setToken(response.token);
        }
      })
    );
  }

  register(userData: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/register`, userData);
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    this.currentUserSubject.next(null);
  }

  // ==== Token Management ====

  setToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
    this.loadUserFromToken();
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    const token = this.getToken();
    if (!token) return false;
    
    // Check if token is expired
    const decoded = jwtDecode(token);
    if (!decoded || !decoded.exp) return false;
    
    const isExpired = Date.now() >= decoded.exp * 1000;
    if (isExpired) {
      this.logout();
      return false;
    }
    
    return true;
  }

  getUserRole(): string | null {
    const token = this.getToken();
    if (!token) return null;
    
    const decoded = jwtDecode(token);
    // .NET roles are usually mapped to a namespaces schema url
    return decoded?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || null;
  }

  // ==== Internal Helpers ====
  private loadUserFromToken(): void {
    const token = this.getToken();
    if (token && this.isAuthenticated()) {
      const decoded = jwtDecode(token);
      // Rough mapping from JWT claims to User object
      const user: User = {
        id: parseInt(decoded.nameid) || 0,
        email: decoded.email || '',
        firstName: decoded.unique_name || decoded.email?.split('@')[0] || 'User',
        lastName: '',
        role: this.getUserRole() as any,
        childId: decoded.child_id || null,
        createdAt: new Date()
      };
      this.currentUserSubject.next(user);
    } else {
      this.currentUserSubject.next(null);
    }
  }
}
