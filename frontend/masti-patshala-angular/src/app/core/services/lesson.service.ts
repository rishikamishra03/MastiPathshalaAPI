import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Lesson {
  id: string;
  courseId: string;
  title: string;
  contentUrl?: string;
  position: number;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class LessonService {
  private apiUrl = `${API_BASE_URL}/Lessons`;

  constructor(private http: HttpClient) {}

  getLessonsByCourse(courseId: string): Observable<Lesson[]> {
    return this.http.get<Lesson[]>(`${this.apiUrl}/course/${courseId}`);
  }

  getLessonById(id: string): Observable<Lesson> {
    return this.http.get<Lesson>(`${this.apiUrl}/${id}`);
  }

  createLesson(dto: Partial<Lesson>): Observable<Lesson> {
    return this.http.post<Lesson>(this.apiUrl, dto);
  }

  updateLesson(id: string, dto: Partial<Lesson>): Observable<Lesson> {
    return this.http.put<Lesson>(`${this.apiUrl}/${id}`, dto);
  }

  deleteLesson(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
