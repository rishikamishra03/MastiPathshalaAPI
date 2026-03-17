import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Quiz {
  id: string;
  courseId?: string;
  lessonId?: string;
  title: string;
  description?: string;
  quizType: number;
  passingScore?: number;
  timeLimitSec?: number;
  isActive: boolean;
}

export interface QuizAttemptResult {
  score: number;
  maxScore: number;
  passed: boolean;
  percentage: number;
}

@Injectable({
  providedIn: 'root'
})
export class QuizService {
  private apiUrl = `${API_BASE_URL}/Quizzes`;

  constructor(private http: HttpClient) {}

  getQuizzes(): Observable<Quiz[]> {
    return this.http.get<Quiz[]>(this.apiUrl);
  }

  getQuizById(id: string): Observable<Quiz> {
    return this.http.get<Quiz>(`${this.apiUrl}/${id}`);
  }

  getQuizzesByCourse(courseId: string): Observable<Quiz[]> {
    return this.http.get<Quiz[]>(`${this.apiUrl}/course/${courseId}`);
  }

  submitQuizAttempt(quizId: string, payload: any): Observable<QuizAttemptResult> {
    return this.http.post<QuizAttemptResult>(`${this.apiUrl}/${quizId}/attempt`, payload);
  }
}
