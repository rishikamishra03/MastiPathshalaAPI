import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Child {
  id: string;
  userId: number;
  parentId: number;
  nickname: string;
  dateOfBirth?: string;
  avatarUrl?: string;
  createdAt: string;
}

export interface CreateChildDto {
  userId: number;
  parentId: number;
  nickname: string;
  dateOfBirth?: string;
  avatarUrl?: string;
}

@Injectable({
  providedIn: 'root'
})
export class ChildService {
  private apiUrl = `${API_BASE_URL}/Children`;

  constructor(private http: HttpClient) {}

  getChildrenForParent(parentId: number): Observable<Child[]> {
    return this.http.get<Child[]>(`${this.apiUrl}/parent/${parentId}`);
  }

  getChildById(id: string): Observable<Child> {
    return this.http.get<Child>(`${this.apiUrl}/${id}`);
  }

  createChild(dto: CreateChildDto): Observable<Child> {
    return this.http.post<Child>(this.apiUrl, dto);
  }

  deleteChild(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
