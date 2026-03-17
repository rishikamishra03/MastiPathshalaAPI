export interface Progress {
  id: number;
  childId: number;
  courseId: number;
  lessonsCompleted: number;
  totalLessons: number;
  percentComplete: number;
  isComplete: boolean;
  lastAccessed: Date;
}
