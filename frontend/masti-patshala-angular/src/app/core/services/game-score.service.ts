import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface GameScore {
  id: string;
  childId: string;
  gameName: string;
  level?: string;
  score: number;
  maxScore?: number;
  achievedAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class GameScoreService {
  private apiUrl = `${API_BASE_URL}/GameScores`;

  constructor(private http: HttpClient) {}

  getScoresForChild(childId: string): Observable<GameScore[]> {
    return this.http.get<GameScore[]>(`${this.apiUrl}/child/${childId}`);
  }

  submitScore(dto: Partial<GameScore>): Observable<GameScore> {
    return this.http.post<GameScore>(this.apiUrl, dto);
  }
}
