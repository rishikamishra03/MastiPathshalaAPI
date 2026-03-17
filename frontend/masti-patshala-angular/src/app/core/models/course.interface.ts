export interface Course {
  id: number;
  title: string;
  description: string;
  level: string; // e.g., 'Beginner', 'Intermediate'
  thumbnailUrl?: string;
  isActive: boolean;
  createdAt: Date;
  updatedAt?: Date;
  lessons?: any[]; // Replaced with Lesson interface later
}
