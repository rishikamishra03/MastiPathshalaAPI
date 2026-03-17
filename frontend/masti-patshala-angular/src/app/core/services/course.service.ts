import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Course {
  id: string;
  title: string;
  category: string;
  description?: string;
  recommendedAgeMin?: number;
  recommendedAgeMax?: number;
  createdById?: number;
  isPublished: boolean;
  createdAt: string;
}

export interface CreateCourseDto {
  title: string;
  description?: string;
  recommendedAgeMin?: number;
  recommendedAgeMax?: number;
  isPublished?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CourseService {
  private apiUrl = `${API_BASE_URL}/Courses`;

  constructor(private http: HttpClient) {}

  getAllCourses(): Observable<Course[]> {
    return this.http.get<Course[]>(this.apiUrl);
  }

  getCourseById(id: string): Observable<Course> {
    return this.http.get<Course>(`${this.apiUrl}/${id}`);
  }

  createCourse(dto: CreateCourseDto): Observable<Course> {
    return this.http.post<Course>(this.apiUrl, dto);
  }

  updateCourse(id: string, dto: Partial<CreateCourseDto>): Observable<Course> {
    return this.http.put<Course>(`${this.apiUrl}/${id}`, dto);
  }

  deleteCourse(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
