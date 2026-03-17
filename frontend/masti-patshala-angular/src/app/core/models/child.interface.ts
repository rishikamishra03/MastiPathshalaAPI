export interface Child {
  id: number;
  parentId: number;
  firstName: string;
  lastName: string;
  age: number;
  avatarUrl?: string;
  totalPoints: number;
  createdAt: Date;
  updatedAt?: Date;
}
