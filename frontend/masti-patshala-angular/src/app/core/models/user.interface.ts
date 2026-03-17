export interface User {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: 'Admin' | 'Parent' | 'Child';
  childId?: string;
  createdAt: Date;
  updatedAt?: Date;
}
