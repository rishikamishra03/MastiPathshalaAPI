import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Reward {
  id: string;
  name: string;
  description?: string;
  points: number;
}

@Injectable({
  providedIn: 'root'
})
export class RewardService {
  private apiUrl = `${API_BASE_URL}/Rewards`;

  constructor(private http: HttpClient) {}

  getRewards(): Observable<Reward[]> {
    return this.http.get<Reward[]>(this.apiUrl);
  }

  getRewardById(id: string): Observable<Reward> {
    return this.http.get<Reward>(`${this.apiUrl}/${id}`);
  }

  grantReward(childId: string, rewardId: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/grant`, { childId, rewardId });
  }
}
