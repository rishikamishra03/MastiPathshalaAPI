import { QuizQuestion } from './quiz-question.interface';

export interface Quiz {
  id: number;
  courseId: number;
  title: string;
  description: string;
  passingScore: number;
  totalPoints: number;
  createdAt: Date;
  questions?: QuizQuestion[];
}
