export interface Reward {
  id: number;
  childId: number;
  title: string;
  description?: string;
  pointsCost: number;
  isRedeemed: boolean;
  redeemedAt?: Date;
  createdAt: Date;
}
