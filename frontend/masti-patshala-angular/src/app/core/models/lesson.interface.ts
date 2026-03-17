export interface Lesson {
  id: number;
  courseId: number;
  title: string;
  content: string;
  videoUrl?: string;
  orderIndex: number;
  createdAt: Date;
  updatedAt?: Date;
}
