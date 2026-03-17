import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Progress {
  id: string;
  childId: string;
  courseId: string;
  lessonId: string;
  status: number;
  percentComplete: number;
  lastAccessedAt?: string;
}

@Injectable({
  providedIn: 'root'
})
export class ProgressService {
  private apiUrl = `${API_BASE_URL}/Progress`;

  constructor(private http: HttpClient) {}

  getProgressForChild(childId: string): Observable<Progress[]> {
    return this.http.get<Progress[]>(`${this.apiUrl}/child/${childId}`);
  }

  getCourseProgress(childId: string, courseId: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/child/${childId}/course/${courseId}`);
  }

  updateProgress(id: string, dto: Partial<Progress>): Observable<Progress> {
    return this.http.put<Progress>(`${this.apiUrl}/${id}`, dto);
  }
}
