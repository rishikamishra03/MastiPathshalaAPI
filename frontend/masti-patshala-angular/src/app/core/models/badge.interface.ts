export interface Badge {
  id: number;
  childId: number;
  name: string;
  description: string;
  iconUrl?: string; // e.g. 'star', 'trophy'
  earnedAt: Date;
}
